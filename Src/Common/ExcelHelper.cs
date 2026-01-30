using LiteTM.Models;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using BorderStyle = NPOI.SS.UserModel.BorderStyle;
using HorizontalAlignment = NPOI.SS.UserModel.HorizontalAlignment;


namespace Common
{

    public class ExcelHelper
    {

        #region 导入Excel到DataTable，自动读取合并的单元格
        /// <summary>
        /// 导入Excel到DataTable，自动读取合并的单元格
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="sheetName"></param>
        /// <param name="hasHeader"></param>
        /// <returns></returns>
        public DataTable ReadExcelWithMergedCells(string filePath, string sheetName = null, bool hasHeader = true)
        {
            DataTable dt = new DataTable();
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                IWorkbook workbook = Path.GetExtension(filePath).ToLower() == ".xlsx"
                    ? new XSSFWorkbook(fs)
                    : new HSSFWorkbook(fs) as IWorkbook;

                ISheet sheet = string.IsNullOrEmpty(sheetName)
                    ? workbook.GetSheetAt(0)
                    : workbook.GetSheet(sheetName);

                // 处理合并单元格区域
                var mergedRegions = sheet.MergedRegions;
                ISet<CellRangeAddress> set = new HashSet<CellRangeAddress>(mergedRegions);

                // 读取表头
                IRow headerRow = sheet.GetRow(sheet.FirstRowNum);
                int cellCount = headerRow.LastCellNum;

                for (int i = headerRow.FirstCellNum; i < cellCount; i++)
                {
                    DataColumn column = new DataColumn(hasHeader
                        ? GetCellValue(headerRow.GetCell(i))
                        : $"Column{i}");
                    dt.Columns.Add(column);
                }

                // 读取数据行
                for (int rowIndex = sheet.FirstRowNum + (hasHeader ? 1 : 0); rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    IRow row = sheet.GetRow(rowIndex);
                    if (row == null) continue;

                    DataRow dataRow = dt.NewRow();
                    for (int colIndex = row.FirstCellNum; colIndex < cellCount; colIndex++)
                    {
                        ICell cell = row.GetCell(colIndex);

                        // 检查是否在合并区域内
                        CellRangeAddress mergedRegion = GetMergedRegion(set, rowIndex, colIndex);
                        if (mergedRegion != null)
                        {
                            // 获取合并区域左上角单元格的值
                            ICell firstCell = sheet.GetRow(mergedRegion.FirstRow)
                                .GetCell(mergedRegion.FirstColumn);
                            dataRow[colIndex] = GetCellValue(firstCell);
                        }
                        else
                        {
                            dataRow[colIndex] = GetCellValue(cell);
                        }
                    }
                    dt.Rows.Add(dataRow);
                }
            }
            return dt;
        }

        private CellRangeAddress GetMergedRegion(ISet<CellRangeAddress> mergedRegions, int row, int col)
        {
            foreach (var region in mergedRegions)
            {
                if (row >= region.FirstRow && row <= region.LastRow &&
                    col >= region.FirstColumn && col <= region.LastColumn)
                {
                    return region;
                }
            }
            return null;
        }

        private string GetCellValue(ICell cell)
        {
            if (cell == null) return string.Empty;

            switch (cell.CellType)
            {
                case CellType.String:
                    return cell.StringCellValue;
                case CellType.Numeric:
                    return cell.NumericCellValue.ToString();
                case CellType.Boolean:
                    return cell.BooleanCellValue.ToString();
                case CellType.Formula:
                    try
                    {
                        return cell.StringCellValue;
                    }
                    catch
                    {
                        return cell.NumericCellValue.ToString();
                    }
                default:
                    return string.Empty;
            }
        }

        #endregion



        #region 导出DataGridView到Excel并支持自动合并单元格
        /// <summary>
        /// 导出DataGridView到Excel并支持自动合并单元格
        /// </summary>
        /// <param name="dataGridView">DataGridView控件</param>
        /// <param name="filePath">保存路径</param>
        /// <param name="mergeColumns">需要合并的列索引</param>
        /// <param name="sheetName">工作表名称</param>
        public bool ExportToExcelWithMerge(DataGridView dataGridView, string filePath, int[] mergeColumns = null, string sheetName = "Sheet1")
        {
            if (dataGridView == null || dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("没有数据可以导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                // 创建工作簿
                IWorkbook workbook = CreateWorkbook(filePath);
                for (int num = 0; num < workbook.NumberOfSheets; num++)
                {
                    if (workbook.GetSheetAt(num).SheetName == sheetName)
                    {
                        workbook.RemoveSheetAt(num);
                        break;
                    }

                }
                ISheet sheet = workbook.CreateSheet(sheetName);

                // 导出表头
                ExportHeader(workbook, sheet, dataGridView);

                // 导出数据,其中第5列是测试结果，第0列是序号
                ExportData(workbook, sheet, dataGridView, mergeColumns, 5, 0);

                // 自动合并单元格
                if (mergeColumns != null && mergeColumns.Length > 0)
                {
                    AutoMergeCells(sheet, dataGridView.Rows.Count, mergeColumns);
                }

                // 保存文件
                SaveWorkbook(workbook, filePath);

                //MessageBox.Show("导出测试结果成功！", "完成",   MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出测试结果失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 根据文件扩展名创建对应的工作簿
        /// </summary>
        private IWorkbook CreateWorkbook(string filePath)
        {
            IWorkbook workbook = null;

            if (File.Exists(filePath))
            {
                // 打开现有文件
                string extension = Path.GetExtension(filePath).ToLower();

                using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    if (extension == ".xlsx")
                    {
                        workbook = new XSSFWorkbook(fileStream);
                    }
                    else if (extension == ".xls")
                    {
                        workbook = new HSSFWorkbook(fileStream);
                    }
                    else
                    {
                        throw new ArgumentException("不支持的Excel文件格式");
                    }
                }
            }
            else
            {
                // 创建新文件
                workbook = new XSSFWorkbook();
            }

            return workbook;

        }

        /// <summary>
        /// 导出表头
        /// </summary>
        private void ExportHeader(IWorkbook workbook, ISheet sheet, DataGridView dataGridView)
        {
            IRow headerRow = sheet.CreateRow(0);
            ICellStyle headerStyle = CreateHeaderStyle(workbook);

            for (int i = 0; i < dataGridView.Columns.Count; i++)
            {
                if (dataGridView.Columns[i].Visible)
                {
                    ICell cell = headerRow.CreateCell(i);
                    cell.SetCellValue(dataGridView.Columns[i].HeaderText);
                    cell.CellStyle = headerStyle;
                }
            }
        }

        /// <summary>
        /// 导出数据行
        /// </summary>
        private void ExportData(IWorkbook workbook, ISheet sheet, DataGridView dataGridView, int[] mergeColumns, int resultCol, int noCol)
        {
            ICellStyle evenRowStyle = CreateDataStyle(workbook, HorizontalAlignment.Left, HSSFColor.Black.Index, HSSFColor.White.Index);
            ICellStyle oddRowStyle = CreateDataStyle(workbook, HorizontalAlignment.Left, HSSFColor.Black.Index, HSSFColor.Grey25Percent.Index);
            ICellStyle passEvenResultStyle = CreateDataStyle(workbook, HorizontalAlignment.Center, HSSFColor.Green.Index, HSSFColor.White.Index);
            ICellStyle failEvenResultStyle = CreateDataStyle(workbook, HorizontalAlignment.Center, HSSFColor.Red.Index, HSSFColor.White.Index);
            ICellStyle defaultEvenResultStyle = CreateDataStyle(workbook, HorizontalAlignment.Center, HSSFColor.Grey50Percent.Index, HSSFColor.White.Index);
            ICellStyle passOddResultStyle = CreateDataStyle(workbook, HorizontalAlignment.Center, HSSFColor.Green.Index, HSSFColor.Grey25Percent.Index);
            ICellStyle failOddResultStyle = CreateDataStyle(workbook, HorizontalAlignment.Center, HSSFColor.Red.Index, HSSFColor.Grey25Percent.Index);
            ICellStyle defaultOddResultStyle = CreateDataStyle(workbook, HorizontalAlignment.Center, HSSFColor.Grey50Percent.Index, HSSFColor.Grey25Percent.Index);

            for (int rowIndex = 0; rowIndex < dataGridView.Rows.Count; rowIndex++)
            {
                DataGridViewRow dgvRow = dataGridView.Rows[rowIndex];
                if (dgvRow.IsNewRow) continue;

                IRow excelRow = sheet.CreateRow(rowIndex + 1);   //+1跳过标题行                
                ICellStyle currentStyle = (rowIndex % 2 == 0) ? evenRowStyle : oddRowStyle; //根据行号奇偶选择样式
                ICellStyle currentPassStyle = (rowIndex % 2 == 0) ? passEvenResultStyle : passOddResultStyle; //根据行号奇偶选择样式
                ICellStyle currentFailStyle = (rowIndex % 2 == 0) ? failEvenResultStyle : failOddResultStyle; //根据行号奇偶选择样式
                ICellStyle currentDefaultStyle = (rowIndex % 2 == 0) ? defaultEvenResultStyle : defaultOddResultStyle; //根据行号奇偶选择样式

                int maxLinesInRow = 1; // 用于计算行高

                for (int colIndex = 0; colIndex < dataGridView.Columns.Count; colIndex++)
                {
                    if (!dataGridView.Columns[colIndex].Visible) continue;

                    ICell cell = excelRow.CreateCell(colIndex);
                    SetCellValue(cell, dgvRow.Cells[colIndex].Value);

                    ///奇偶行设定不同的背景色
                    bool isMergeColumn = false;
                    if (mergeColumns != null)
                    {
                        foreach (var num in mergeColumns)
                        {
                            if (colIndex == num)   //判断是否是合并列，只要是，循环退出
                            {
                                isMergeColumn = true;
                                break;
                            }
                        }
                    }

                    if (!isMergeColumn)   //非合并列，隔行设背景色
                    {
                        cell.CellStyle = currentStyle;
                    }
                    else if (isMergeColumn)
                    {
                        cell.CellStyle = evenRowStyle;  //合并行，按照偶行设定背景色
                    }


                    // 针对"Test Result"列（第5列）设置特殊颜色
                    if (colIndex == resultCol) // Test Result列索引
                    {
                        string status = dgvRow.Cells[colIndex].Value?.ToString() ?? string.Empty;

                        if (status == "Pass")
                        {
                            cell.CellStyle = currentPassStyle;
                        }
                        else if (status == "Fail")
                        {
                            cell.CellStyle = currentFailStyle;
                        }
                        else
                        {
                            cell.CellStyle = currentDefaultStyle;
                        }
                    }

                    // 针对"序号"列（第0列）,设置为数字格式,并且从1开始编号
                    if (colIndex == noCol) // 
                    {
                        cell.CellStyle.DataFormat = workbook.CreateDataFormat().GetFormat("0"); // 设置为数字格式
                        cell.SetCellValue(rowIndex + 1); // 设置序号，从1开始
                    }

                    // 统计当前单元格文本的行数（考虑换行符）
                    string cellText = GetCellValue(cell);
                    if (!string.IsNullOrEmpty(cellText))
                    {
                        var lines = cellText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                        if (lines.Length > maxLinesInRow) maxLinesInRow = lines.Length;
                    }

                    // 自动调整列宽
                    sheet.AutoSizeColumn(colIndex);
                }

                // 根据最大行数计算行高（单位：点）
                // 每行文本大约占 15pt（可根据字体大小调整），最小 20pt，上限 200pt
                double approximatePerLinePt = 15.0;
                double calculatedHeight = Math.Max(20.0, maxLinesInRow * approximatePerLinePt);
                calculatedHeight = Math.Min(calculatedHeight, 200.0);
                excelRow.HeightInPoints = (float)calculatedHeight;

                // 保留原来的注释：不再使用 AutoSizeRow（部分 NPOI 版本可能没有该方法）
                // sheet.AutoSizeRow(rowIndex);  //自动调整行高
            }


        }

        /// <summary>
        /// 自动合并单元格 - 优化算法
        /// </summary>
        private void AutoMergeCells(ISheet sheet, int rowCount, int[] mergeColumns)
        {
            foreach (int colIndex in mergeColumns)
            {
                if (colIndex < 0 || colIndex >= sheet.GetRow(0).Cells.Count)
                    continue;

                int startRow = 1;
                string previousValue = GetCellValue(sheet.GetRow(startRow)?.GetCell(colIndex));

                for (int currentRow = startRow + 1; currentRow <= rowCount; currentRow++)
                {
                    IRow currentRowObj = sheet.GetRow(currentRow);
                    if (currentRowObj == null) continue;

                    string currentValue = GetCellValue(currentRowObj.GetCell(colIndex));

                    if (currentValue != previousValue)
                    {
                        // 合并上一个区间的单元格
                        if (currentRow - startRow > 1)
                        {
                            sheet.AddMergedRegion(new CellRangeAddress(
                                startRow,
                                currentRow - 1,
                                colIndex,
                                colIndex
                            ));
                        }
                        startRow = currentRow;
                        previousValue = currentValue;
                    }

                    // 处理最后一行
                    if (currentRow == rowCount && startRow < currentRow)
                    {
                        sheet.AddMergedRegion(new CellRangeAddress(
                            startRow,
                            currentRow,
                            colIndex,
                            colIndex
                        ));
                    }
                }
            }
        }

        /// <summary>
        /// 自动调整列宽
        /// </summary>
        //private  void AutoSizeColumns(ISheet sheet, int columnCount)
        //{
        //    for (int i = 0; i < columnCount; i++)
        //    {
        //        sheet.AutoSizeColumn(i);
        //    }
        //}

        private void AutoSizeColumns(ISheet sheet, int columnCount)
        {
            const int maxAllowedChars = 60; // 列宽最大字符数（可调整）
            for (int col = 0; col < columnCount; col++)
            {
                int maxChars = 0;

                for (int r = sheet.FirstRowNum; r <= sheet.LastRowNum; r++)
                {
                    IRow row = sheet.GetRow(r);
                    if (row == null) continue;
                    ICell cell = row.GetCell(col);
                    if (cell == null) continue;

                    string text = GetCellValue(cell);
                    if (string.IsNullOrEmpty(text)) continue;

                    // 按回车换行拆分（兼容 \r\n 和 \n）
                    var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                    foreach (var line in lines)
                    {
                        if (line.Length > maxChars) maxChars = line.Length;
                    }
                }

                // 增加一点缓冲
                int chars = Math.Min(maxChars + 2, maxAllowedChars);
                // NPOI 列宽单位是 1/256 个字符宽度
                sheet.SetColumnWidth(col, chars * 256);
            }
        }

        /// <summary>
        /// 设置单元格值
        /// </summary>
        private void SetCellValue(ICell cell, object value)
        {
            if (value == null) return;

            switch (value)
            {
                case string strVal:
                    cell.SetCellValue(strVal);
                    break;
                case int intVal:
                    cell.SetCellValue(intVal);
                    break;
                case long longVal:
                    cell.SetCellValue(longVal);
                    break;
                case double doubleVal:
                    cell.SetCellValue(doubleVal);
                    break;
                case decimal decimalVal:
                    cell.SetCellValue(Convert.ToDouble(decimalVal));
                    break;
                case DateTime dateVal:
                    cell.SetCellValue(dateVal);
                    break;
                case bool boolVal:
                    cell.SetCellValue(boolVal);
                    break;
                default:
                    cell.SetCellValue(value.ToString());
                    break;
            }
        }


        /// <summary>
        /// 创建表头样式
        /// </summary>
        private static ICellStyle CreateHeaderStyle(IWorkbook workbook)
        {
            ICellStyle style = workbook.CreateCellStyle();
            IFont font = workbook.CreateFont();

            font.FontName = "微软雅黑";
            font.FontHeightInPoints = 11;
            font.IsBold = true;

            style.SetFont(font);
            style.Alignment = HorizontalAlignment.Center;
            style.VerticalAlignment = VerticalAlignment.Center;
            style.FillForegroundColor = IndexedColors.Grey25Percent.Index;
            style.FillPattern = FillPattern.SolidForeground;

            // 设置边框
            style.BorderBottom = BorderStyle.Thin;
            style.BorderLeft = BorderStyle.Thin;
            style.BorderRight = BorderStyle.Thin;
            style.BorderTop = BorderStyle.Thin;

            return style;
        }

        /// <summary>
        /// 创建默认数据行样式
        /// </summary>
        private static ICellStyle CreateDataStyle(IWorkbook workbook, HorizontalAlignment horizontalAlignment, short fontColor, short foreGroundColor)
        {
            ICellStyle style = workbook.CreateCellStyle();
            IFont font = workbook.CreateFont();

            font.FontName = "微软雅黑";
            font.FontHeightInPoints = 10;
            font.Color = fontColor;

            style.SetFont(font);
            style.Alignment = horizontalAlignment;
            style.VerticalAlignment = VerticalAlignment.Center;
            style.FillForegroundColor = foreGroundColor;
            style.FillPattern = FillPattern.SolidForeground;  //这句一定要，否则上面一句不起效
            style.WrapText = true;

            // 设置边框
            style.BorderBottom = BorderStyle.Thin;
            style.BorderLeft = BorderStyle.Thin;
            style.BorderRight = BorderStyle.Thin;
            style.BorderTop = BorderStyle.Thin;

            return style;
        }

        /// <summary>
        /// 保存工作簿
        /// </summary>
        private static void SaveWorkbook(IWorkbook workbook, string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }

        #endregion


        public static string GetSheetName(string outputFile, int sheetNumber)
        {
            string sheetName = string.Empty;

            using (FileStream fs = new FileStream(outputFile, FileMode.Open, FileAccess.Read))
            {
                IWorkbook workbook = Path.GetExtension(outputFile).ToLower() == ".xlsx"
                    ? new XSSFWorkbook(fs)
                    : new HSSFWorkbook(fs) as IWorkbook;

                sheetName = workbook.GetSheetName(sheetNumber);

            }

            return sheetName;
        }
    }
}
