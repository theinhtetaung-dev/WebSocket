# SignalR Realtime Chat

ဒီ project က ASP.NET Core SignalR API နဲ့ MVC/Console clients အသုံးပြုထားတဲ့ beginner-friendly realtime chat နမူနာဖြစ်ပါတယ်။ Database မပါသေးတဲ့အတွက် server restart လုပ်ရင် အရင် message တွေ မကျန်ပါဘူး။

## လိုအပ်ချက်

- .NET 10 SDK

SignalR server က ASP.NET Core ထဲမှာ ပါပြီးသားဖြစ်ပါတယ်။ Console clients နှစ်ခုမှာ `Microsoft.AspNetCore.SignalR.Client` package ကို အသုံးပြုထားပါတယ်။

## Run လုပ်နည်း

Terminal သုံးခုဖွင့်ပြီး အောက်ပါ command တွေကို တစ်ခုစီ run ပါ။

### 1. Chat server

```powershell
dotnet run --project WebSocket.ChatWebAPI --launch-profile http
```

### 2. MVC Client A

```powershell
dotnet run --project WebSocket.MVCClientA --launch-profile http
```

### 3. MVC Client B

```powershell
dotnet run --project WebSocket.MVCClientB --launch-profile http
```

Browser မှာ Client A အတွက် `http://localhost:5270` နဲ့ Client B အတွက် `http://localhost:5111` ကိုဖွင့်ပါ။ Client တစ်ခုစီမှာ နာမည်ထည့်ပြီး message ပို့နိုင်ပြီး နှစ်ခုစလုံးမှာ message ကို realtime မြင်ရပါမယ်။

## Message စီးဆင်းပုံ

1. MVC browser client က API ရဲ့ `SendMessage` hub method ကို ခေါ်ပါတယ်။
2. `ChatHub` က username နဲ့ message ကို စစ်ဆေးပါတယ်။
3. Server က clients အားလုံးဆီ `ReceiveMessage` event နဲ့ message broadcast လုပ်ပါတယ်။
4. Browser client ရဲ့ `connection.on(...)` handler က message ကို chat UI မှာ ပြပါတယ်။
