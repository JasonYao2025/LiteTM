# LiteTM [中文](https://github.com/JasonYao2025/LiteToolSuite/blob/main/Docs/README.md) |English

## 1. LiteTM Introduction‌

LiteTM, with the Chinese name ‌Simple Test Management System‌, is a test management system developed by Jason and provided with technical support. It includes test project management, test case management, test plan management, test report management, and more. It aims to improve software testing efficiency and help test engineers generate test reports.

## ‌2. LiteTM Usage Notes‌

Using this project, please indicate the source.
Vision: To make testers' work easier. If you like this project, welcome to give it a star.
The author, contributors, and related parties are not responsible for any direct or indirect consequences arising from the use of this open-source project.
It is prohibited to use this open-source project for: actions that violate laws, regulations, or public order and good morals; infringing on others' privacy, intellectual property rights, or other legitimate rights and interests; scenarios that may cause harm to persons, property, or the environment.

## ‌3. LiteTM Release History‌

2026.01.10 LiteTM version 1.0 officially open-sourced and launched.

## ‌4. LiteTM Development Purpose‌

The initial idea was to make it convenient for test engineers to write test reports. However, it was realized that to write a test report, providing a test environment and selecting test reports or test suites are necessary, which in turn requires a test case repository. Therefore, it ultimately evolved into a simple test management system, excluding a bug management system. The main functions include:

[√] Test project and test environment management
[√] Test case library management, including importing test cases
[√] Test suite management
[√] Test report management
[√] Database file import/export, etc.

## ‌5. LiteTM Architecture‌

LiteTM's code follows the MVC architecture, explained as follows:

- Forms: Include UI, controls, and corresponding event handling.
- Models: All entity classes are placed in this directory for easy parsing of JSON files.
- BLL: This directory contains all business logic processing.
- Common: Defines many helper classes, such as HttpClientHelper, LanguageHelper, RegexHelper, SecurityHelper, SQLiteHelper, StringHelper, TimeHelper, to facilitate method calls in forms and BLL.

## ‌6. LiteTM Contributors‌

Currently, it's just me. I hope more people will participate in the future to help me improve it.

## ‌7. How to run LiteTM‌

Please follows steps below:

- Project Download: Please git clone https://github.com/JasonYao2025/LiteToolSuite.git
- Open Project: Use VS2022 to open the project file.
- Copy Files: Copy the icon files, database files, and two Excel templates from the Docs directory to the compilation directory.
- Compile and Run: Use VS2022 to compile and run.

If you have any questions, you can contact the author: yaozhikui@sina.com

## ‌8. LiteTM Future Plans‌

Currently, Only Excel template can be imported as test case. In the  Future, more case templates e.g. mind map file can be imported to test case repository.

Also, the current case template is fixed; future considerations may involve making it more flexible.
