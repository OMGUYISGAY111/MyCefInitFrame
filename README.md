# 我的cefSharp初始框架

## 技术栈
vue + ts + C#(CEFSharp)

## 初始化
在项目根目录运行pnpm run setup

## 使用

### 命令
pnpm run build: 产物在根目录的publish，
打开里面的exe就能用
(exe名字为host/MyCefApp.csproj的PropertyGroup标签里的AssemblyName标签的内容)

pnpm run dev: 开发用

### 内容

#### host
Cef相关代码存放地点

#### render
vue前端相关代码存放地点

## 疑问

### 如何修改导出的exe名字
修改host/MyCefApp.csproj的PropertyGroup标签里的AssemblyName标签的内容

### 如何在JS里使用C#函数
在host的backendApi.cs里放函数，然后在vue组件里用waitForBackend函数获取backend,然后可以通过backend调用放置的函数(注意更新types的cef.d.ts)

### 如何在C#里调用JS代码
Form1里：在cs文件里调用Form的chrome字段的
chrome.ExecuteScriptAsync(script)方法