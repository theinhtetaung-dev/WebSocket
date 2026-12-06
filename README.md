# SignalR Realtime Chat

ဒီ project က ASP.NET Core SignalR server နဲ့ Console clients နှစ်ခု အသုံးပြုထားတဲ့ beginner-friendly realtime chat နမူနာဖြစ်ပါတယ်။ Database မပါသေးတဲ့အတွက် server restart လုပ်ရင် အရင် message တွေ မကျန်ပါဘူး။

## လိုအပ်ချက်

- .NET 10 SDK

SignalR server က ASP.NET Core ထဲမှာ ပါပြီးသားဖြစ်ပါတယ်။ Console clients နှစ်ခုမှာ `Microsoft.AspNetCore.SignalR.Client` package ကို အသုံးပြုထားပါတယ်။

## Run လုပ်နည်း

Terminal သုံးခုဖွင့်ပြီး အောက်ပါ command တွေကို တစ်ခုစီ run ပါ။

### 1. Chat server

```powershell
dotnet run --project WebSocket.ChatWebAPI --launch-profile http
```

### 2. Client A

```powershell
dotnet run --project WebSocket.ConsoleClientA
```

### 3. Client B

```powershell
dotnet run --project WebSocket.ConsoleClientB
```

Client တစ်ခုစီမှာ နာမည်ထည့်ပြီး message ပို့နိုင်ပါတယ်။ Client နှစ်ခုစလုံးမှာ message ကို realtime မြင်ရပါမယ်။ Chat မှထွက်ရန် `/exit` ရိုက်ပါ။

## Message စီးဆင်းပုံ

1. Console client က server ရဲ့ `SendMessage` hub method ကို ခေါ်ပါတယ်။
2. `ChatHub` က username နဲ့ message ကို စစ်ဆေးပါတယ်။
3. Server က clients အားလုံးဆီ `ReceiveMessage` event နဲ့ message broadcast လုပ်ပါတယ်။
4. Client ရဲ့ `connection.On(...)` handler က message ကို console မှာ ပြပါတယ်။
