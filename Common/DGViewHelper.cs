using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Common
{
    public class DGViewHelper
    {
        private DataGridView mGrid;
        private Color mOddRowBackColor;
        private Color mHeaderBackColor;
        private Color mEvenRowBackColor;
        private Color mGridColor;
        private string mColumnWidth;
        private string mColumnAlignment;
        private Font mHeaderFont;
        private int mHeaderHeight;
        private Color mHeaderForeColor;
        private int mRowHeaderWidth;
        private int mRowHeight;
        private Font mRowFont;
        private Color mBackColor;


        public DataGridView Grid
        {
            get { return mGrid; }
            set
            {
                mGrid = value;
                mGrid.BorderStyle = BorderStyle.None;
                mGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                mGrid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                mGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                mGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                mGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
                mGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                mGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                mGrid.EnableHeadersVisualStyles = false;
                mGrid.AllowUserToResizeRows = false;
                mGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                mGrid.ReadOnly = true;
                mGrid.AllowUserToAddRows = false;
                mGrid.AllowUserToDeleteRows = false;
                for (int i = 0; i < mGrid.Columns.Count; i++)
                {
                    mGrid.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
        }

       
        public Color OddRowBackColor
        {
            get { return mOddRowBackColor; }
            set
            {
                mOddRowBackColor = value;
                if (mGrid.Rows.Count == 0) return;
                for (int i = 0; i < mGrid.Rows.Count; i += 2)
                {
                    mGrid.Rows[i].DefaultCellStyle.BackColor = value;
                }
            }
        }


        public Color HeaderBackColor
        {
            get { return mHeaderBackColor; }
            set
            {
                mHeaderBackColor = value;
                mGrid.ColumnHeadersDefaultCellStyle.BackColor = value;
            }
        }


        public Color EvenRowBackColor
        {
            get { return mEvenRowBackColor; }
            set
            {
                mEvenRowBackColor = value;
                if (mGrid.Rows.Count == 0) return;
                for (int i = 1; i < mGrid.Rows.Count; i += 2)
                {
                    mGrid.Rows[i].DefaultCellStyle.BackColor = value;
                }
            }
        }

        
        public Color GridColor
        {
            get { return mGridColor; }
            set
            {
                mGridColor = value;
                mGrid.GridColor = value;
            }
        }

       
        public string ColumnWidth
        {
            get { return mColumnWidth; }
            set
            {
                mColumnWidth = value;
                int mColCount = mGrid.ColumnCount;
                string[] mWidths = value.Split(';');
                for (int i = 0; i < mWidths.Length; i++)
                {
                    if (i + 1 > mColCount) break;
                    if (Convert.ToInt32(mWidths[i]) <= 0)
                    {
                        mGrid.Columns[i].Visible = false;
                    }
                    else
                    {
                        mGrid.Columns[i].Width = Convert.ToInt32(mWidths[i]);
                    }
                }
            }
        }

        public string ColumnAlignment
        {
            get { return mColumnAlignment; }
            set
            {
                mColumnAlignment = value;
                int mColCount = mGrid.ColumnCount;
                string[] mAlignments = value.Split(';');
                for (int i = 0; i < mAlignments.Length; i++)
                {
                    if (i + 1 > mColCount) break;
                    switch (mAlignments[i])
                    {
                        case "L":
                            mGrid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                            break;
                        case "R":
                            mGrid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            break;
                        case "M":
                            mGrid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            break;
                        default:
                            mGrid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                            break;
                    }
                }
            }
        }

       
        public Font HeaderFont
        {
            get { return mHeaderFont; }
            set
            {
                mHeaderFont = value;
                mGrid.ColumnHeadersDefaultCellStyle.Font = value;
            }
        }

       
        public int HeaderHeight
        {
            get { return mHeaderHeight; }
            set
            {
                mHeaderHeight = value;
                mGrid.ColumnHeadersHeight = value;
            }
        }

     
        public Color HeaderForeColor
        {
            get { return mHeaderForeColor; }
            set
            {
                mHeaderForeColor = value;
                mGrid.ColumnHeadersDefaultCellStyle.ForeColor = value;
            }
        }

        
        public int RowHeaderWidth
        {
            get { return mRowHeaderWidth; }
            set
            {
                mRowHeaderWidth = value;
                mGrid.RowHeadersWidth = value;
            }
        }

       
        public int RowHeight
        {
            get { return mRowHeight; }
            set
            {
                mRowHeight = value;
                for (int i = 0; i < mGrid.Rows.Count; i++)
                {
                    mGrid.Rows[i].Height = value;
                }
            }
        }

        
        public Font RowFont
        {
            get { return mRowFont; }
            set
            {
                mRowFont = value;
                mGrid.RowsDefaultCellStyle.Font = value;
            }
        }

        
        public Color BackColor
        {
            get { return mBackColor; }
            set
            {
                mBackColor = value;
                mGrid.BackgroundColor = value;
            }
        }

        public DGViewHelper(DataGridView TargetGrid, Color BackColor, Font HeaderFont, int HeaderHeight,
            Color HeaderBackColor, Color HeaderForeColor, int RowHeaderWidth,
            Font RowFont, int RowHeight, Color OddRowBackColor, Color EvenRowBackColor,
            Color GridColor, string ColumnWidth, string ColumnAlignment)
        {
            this.Grid = TargetGrid;
            this.BackColor = BackColor;

            this.HeaderFont = HeaderFont;
            this.HeaderHeight = HeaderHeight;
            this.HeaderBackColor = HeaderBackColor;
            this.HeaderForeColor = HeaderForeColor;
            this.RowHeaderWidth = RowHeaderWidth;

            this.RowFont = RowFont;
            this.RowHeight = RowHeight;
            this.OddRowBackColor = OddRowBackColor;
            this.EvenRowBackColor = EvenRowBackColor;

            this.GridColor = GridColor;
            this.ColumnWidth = ColumnWidth;
            this.ColumnAlignment = ColumnAlignment;
        }

        public void ReSetStyle()
        {
            ReSetStyle(this.BackColor, this.HeaderFont, this.HeaderHeight, this.HeaderBackColor, this.HeaderForeColor, this.RowHeaderWidth,
                     this.RowFont, this.RowHeight, this.OddRowBackColor, this.EvenRowBackColor, this.GridColor, this.ColumnWidth, this.ColumnAlignment);
        }

        public void ReSetStyle(Color BackColor, Font HeaderFont, int HeaderHeight,
            Color HeaderBackColor, Color HeaderForeColor, int RowHeaderWidth,
            Font RowFont, int RowHeight, Color OddRowBackColor, Color EvenRowBackColor,
            Color GridColor, string ColumnWidth, string ColumnAlignment)
        {
            this.BackColor = BackColor;

            this.HeaderFont = HeaderFont;
            this.HeaderHeight = HeaderHeight;
            this.HeaderBackColor = HeaderBackColor;
            this.HeaderForeColor = HeaderForeColor;
            this.RowHeaderWidth = RowHeaderWidth;

            this.RowFont = RowFont;
            this.RowHeight = RowHeight;
            this.OddRowBackColor = OddRowBackColor;
            this.EvenRowBackColor = EvenRowBackColor;

            this.GridColor = GridColor;
            this.ColumnWidth = ColumnWidth;
            this.ColumnAlignment = ColumnAlignment;
        }        
    }
}
