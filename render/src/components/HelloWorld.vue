<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import heroImg from '../assets/hero.png'
import viteLogo from '../assets/vite.svg'
import vueLogo from '../assets/vue.svg'
import type { CefBackend } from '../types/cef';

//C#函数 -> JS执行
async function ensureBackendBound(timeoutMs = 5000) {

  //已经绑好了
  if (window.backend) {
    return;
  }

  // 如果 CefSharp 的绑定 API 不存在（例如在纯浏览器里跑），直接返回
  if (typeof (window as any).CefSharp === 'undefined') {
    console.warn('CefSharp 绑定 API 不存在，可能不在 CEF 环境中');
    return;
  }

  try {
    // 主动触发绑定，等待 backend 可用
    await (window as any).CefSharp.BindObjectAsync('backend');
  } catch (err) {
    console.error('BindObjectAsync 失败:', err);
    return;
  }

  // 绑定完成后，window.backend 应该已经就绪
  if (!window.backend) {
    throw new Error('绑定完成但 window.backend 仍不可用');
  }
}

async function waitForBackend(timeoutMs = 5000): Promise<CefBackend> {
    
  try {
    await ensureBackendBound();  
  } catch (error) {
    console.log(error);
  }

  return window.backend

}

async function CheckVersion() {
  try {
    const backend = await waitForBackend();
    const ver = await backend.getVersion()
    console.log(`当前版本:${ver}`)
  } catch (err) {
    console.log("C#调用失败",err)
  }
}

async function readFile(path:string) {
  try {
    const backend = await waitForBackend();
    const ctx:string = await backend.readFile(path);
    console.log(ctx);
  } catch (error) {
    console.log("C#调用失败:",error)    
  }
}

function handleBackend(event:Event) {
  console.log(event);
}

const count = ref(0)

CheckVersion();

onMounted(() => {
  CheckVersion();
  readFile("lol");
  document.addEventListener('backend-message',handleBackend);
})

onUnmounted(() => {
  document.removeEventListener('backend-message',handleBackend);
})
</script>

<template>
  <section id="center">
    <div class="hero">
      <img :src="heroImg" class="base" width="170" height="179" alt="" />
      <img :src="vueLogo" class="framework" alt="Vue logo" />
      <img :src="viteLogo" class="vite" alt="Vite logo" />
    </div>
    <div>
      <h1>Get fked</h1>
      <p>Edit <code>src/App.vue</code> and save to test <code>HMR</code></p>
    </div>
    <button type="button" class="counter" @click="count++">
      Count is {{ count }}
    </button>
  </section>

  <div class="ticks"></div>

  <section id="next-steps">
    <div id="docs">
      <svg class="icon" role="presentation" aria-hidden="true">
        <use href="/icons.svg#documentation-icon"></use>
      </svg>
      <h2>Documentation</h2>
      <p>Your questions, answered</p>
      <ul>
        <li>
          <a href="https://vite.dev/" target="_blank">
            <img class="logo" :src="viteLogo" alt="" />
            Explore Vite
          </a>
        </li>
        <li>
          <a href="https://vuejs.org/" target="_blank">
            <img class="button-icon" :src="vueLogo" alt="" />
            Learn more
          </a>
        </li>
      </ul>
    </div>
    <div id="social">
      <svg class="icon" role="presentation" aria-hidden="true">
        <use href="/icons.svg#social-icon"></use>
      </svg>
      <h2>Connect with us</h2>
      <p>Join the Vite community</p>
      <ul>
        <li>
          <a href="https://github.com/vitejs/vite" target="_blank">
            <svg class="button-icon" role="presentation" aria-hidden="true">
              <use href="/icons.svg#github-icon"></use>
            </svg>
            GitHub
          </a>
        </li>
        <li>
          <a href="https://chat.vite.dev/" target="_blank">
            <svg class="button-icon" role="presentation" aria-hidden="true">
              <use href="/icons.svg#discord-icon"></use>
            </svg>
            Discord
          </a>
        </li>
        <li>
          <a href="https://x.com/vite_js" target="_blank">
            <svg class="button-icon" role="presentation" aria-hidden="true">
              <use href="/icons.svg#x-icon"></use>
            </svg>
            X.com
          </a>
        </li>
        <li>
          <a href="https://bsky.app/profile/vite.dev" target="_blank">
            <svg class="button-icon" role="presentation" aria-hidden="true">
              <use href="/icons.svg#bluesky-icon"></use>
            </svg>
            Bluesky
          </a>
        </li>
      </ul>
    </div>
  </section>

  <div class="ticks"></div>
  <section id="spacer"></section>
</template>
