# 🧩 Unity mini loyihalar — yangi boshlovchilar uchun

Unity'ni endi o'rganayotganlar uchun kichik, tushunarli loyihalar. Har bir papka — **alohida Unity loyihasi** (Unity 6000.6.2f1). Kod izohlari o'zbek tilida.

> English: small beginner Unity 6 projects with Uzbek code comments. Each folder is a separate Unity project. MIT licensed.

| Papka | Nima | Nimani o'rganasiz |
| --- | --- | --- |
| [`coin-game/`](coin-game) | Tanga yig'ish o'yini: shar bilan yurib, barcha tangalarni yig'asiz | `Rigidbody` harakati, trigger collider, kamera kuzatishi, oddiy GameManager |
| [`roomify/`](roomify) | Xona va mebel bilan ishlash | Klaviatura bilan harakat (`Input.GetAxis`), mebel bilan to'qnashuv, taymer |
| [`city/`](city) | Oddiy shahar sahnasi | Sahna yig'ish, materiallar |
| [`simple-road/`](simple-road) | Terrain ustida yo'l | Terrain vositalari |

## 🚀 Qanday ochiladi

1. [Unity Hub](https://unity.com/download) orqali **Unity 6000.6.2f1** (yoki yangiroq 6000.x) o'rnating.
2. Repozitoriyani yuklab oling:
   ```bash
   git clone https://github.com/aliiy-dev/unity-mini-projects.git
   ```
3. Unity Hub → **Add project from disk** → kerakli papkani (masalan `coin-game`) tanlang.
4. `Assets/.../Scenes` ichidagi sahnani ochib ▶ **Play** bosing.

## 🪙 Coin Game boshqaruvi

**E S D F** (ESDF: E — oldinga, S — chapga, D — orqaga, F — o'ngga) yoki strelkalar — sharni yurgizish. Vaqt tugaguncha hamma tangani yig'sangiz — g'alaba.

Kod: `coin-game/Assets/CoinGame/Scripts/` — `PlayerController.cs`, `Coin.cs`, `CameraFollow.cs`, `GameManager.cs`. Har bir qator izohlangan, o'qib chiqishni shu yerdan boshlang.

## Keyingi qadam

Kattaroq ochiq kodli o'yinlarimiz:
- [Gang Runner](https://github.com/aliiy-dev/gang-runner) — endless runner + telefon pulti bilan multiplayer
- [Zombi Qal'asi 2](https://github.com/aliiy-dev/zombi-qalasi-2) — low-poly FPS, botlar, LAN
- [Focus Craft](https://github.com/aliiy-dev/focus-craft) — produktivlik o'yini
- [CS Multiplayer](https://github.com/aliiy-dev/cs-multiplayer) — Photon PUN 2 bilan onlayn FPS

## 📜 Litsenziya

[MIT](LICENSE) — bemalol ishlating va o'zgartiring.
