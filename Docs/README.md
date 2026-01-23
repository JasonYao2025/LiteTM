# LiteTM 中文 | [English](https://github.com/JasonYao2025/LiteToolSuite/blob/main/Docs/README-EN.md) 

### 1. LiteTM 简介

LiteTM，中文名**简单测试管理系统**，由Jason研发并提供技术支持的测试管理系统，包括测试项目管理、测试用例管理、测试计划管理和测试报告管理等等。旨在提升软件测试工作效率和帮助测试工程师生成测试报告。

### 2. LiteTM 使用必读
- 使用本项目，请注明出处。
- 愿景：让测试工作者更加轻松地完成工作。倘若您喜欢本项目，欢迎给予star支持。
- 作者、贡献者及关联方不承担任何因使用本开源项目导致的直接或间接责任。
- 禁止将本开源项目用于：违反法律法规或公序良俗的行为；侵害他人隐私、知识产权或其他合法权益；可能对人身、财产或环境造成危害的场景。
  
### 3. LiteTM 发布历史
- 2026.01.10  LiteTM 1.0 版本正式开源，正式上线。

### 4. LiteTM 开发目的

最初的想法是方便测试工程师写test report，但是发现要写test report，需要提供测试环境，需要选择测试报告或者测试suite，那么测试用例库又是必须的，所以最终就写成了一个简单的测试管理系统，不包括Bug管理系统，主要功能包括：

- [x] 测试项目和测试环境管理
- [x] 测试用例库管理，包括导入测试用例
- [x] 测试套件管理
- [x] 测试报告管理
- [x] 数据库文件的导入导出等

### 5. LiteTM 架构

LiteToolSuite的代码follow MVC的架构，说明如下：

- 窗体：包括UI、控件和对应事件的处理。
- Models：实体类都放这个目录下，方便用于json文件的解析。
- BLL: 此目录下存放所有的业务处理，
- Common：定义了很多的helper类，比如HttpClientHelper，LanguageHelper，RegexHelper, SecurityHelper, SQLiteHelper, StringHelper, TimeHelper， 方便窗体和BLL中的方法调用。

### 6. LiteTM贡献者

- 目前还只有我一个人，希望未来有更多的人参与，帮我改进。

### 7. LiteTM 使用简单说明

- 项目下载：请git clone https://github.com/JasonYao2025/LiteToolSuite.git 
- 打开项目：使用VS2022可以打开工程文件
- 复制文件：复制 Docs目录下面的图标文件，数据库文件和两个excel模板到 编译目录下面
- 编译运行：使用VS2022编译运行即可

如果有任何问题，可以联系作者:  yaozhikui@sina.com 

### 8. LiteTM未来的规划

目前LiteTM目前只能导入Excel的模板, 未来规划可以直接导入思维导图的case。而且目前的case模板定死了，未来考虑是否可以做成灵活的。

现在是个人版，未来可以准备开发Team版本，SAAS版本

 



