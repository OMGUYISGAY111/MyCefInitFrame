// src/types/cef.d.ts

// 描述 C# 端 BackendBridge 暴露出来的接口
export interface CefBackend {
  getVersion(): Promise<string>;
  readFile(path: string): Promise<string>;
  // 以后 C# 端加了新方法，在这里补上对应声明
}

declare global {
  interface Window {
    backend: CefBackend;
  }
}

export {}; // 让这个文件成为模块，避免全局污染