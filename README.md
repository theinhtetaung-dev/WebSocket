# SignalR Realtime Chat

> ASP.NET Core SignalR ကို အသုံးပြုပြီး browser နဲ့ console clients များကြား message တွေကို realtime ပို့လွှတ်ပြသပေးတဲ့ ရိုးရှင်းသော group chat sample ဖြစ်ပါတယ်။

## Overview

ဒီ solution မှာ central SignalR server တစ်ခု၊ MVC web clients နှစ်ခုနဲ့ console clients နှစ်ခု ပါဝင်ပါတယ်။ Client တစ်ခုက message ပို့လိုက်တာနဲ့ server က ချိတ်ဆက်ထားတဲ့ clients အားလုံးဆီ ချက်ချင်း broadcast ပြန်လုပ်ပေးပါတယ်။

- Realtime group messaging
- Browser နဲ့ console client support
- Automatic reconnect
- Empty message validation
- Responsive chat interface
- Database မလိုအပ်သော in-memory demo

## System architecture

```mermaid
%%{init: {"theme":"base","themeVariables":{"primaryColor":"#2563eb","primaryTextColor":"#ffffff","primaryBorderColor":"#1d4ed8","lineColor":"#1e3a8a","secondaryColor":"#eff6ff","tertiaryColor":"#f8fafc","fontFamily":"Inter, ui-sans-serif, system-ui"},"flowchart":{"curve":"stepBefore","nodeSpacing":34,"rankSpacing":48}}}%%
flowchart TB
    subgraph Clients[Client applications]
        direction LR
        A[MVC Client A<br/>Browser UI]
        B[MVC Client B<br/>Browser UI]
        C[Console Client A<br/>Terminal]
        D[Console Client B<br/>Terminal]
    end

    subgraph Server[ASP.NET Core SignalR Server]
        E[Chat endpoint<br/>/chatHub]
        F[ChatHub<br/>SendMessage]
        G[SignalR broadcaster<br/>Clients.All]
        E --> F --> G
    end

    A -->|SignalR connection| E
    B -->|SignalR connection| E
    C -->|SignalR connection| E
    D -->|SignalR connection| E

    G -. ReceiveMessage event .-> A
    G -. ReceiveMessage event .-> B
    G -. ReceiveMessage event .-> C
    G -. ReceiveMessage event .-> D

    H[(No database<br/>Messages are not persisted)]
    Server ~~~ H

    classDef client fill:#eff6ff,stroke:#3b82f6,color:#172554,stroke-width:1px;
    classDef endpoint fill:#2563eb,stroke:#1d4ed8,color:#ffffff,stroke-width:2px;
    classDef note fill:#f8fafc,stroke:#94a3b8,color:#475569,stroke-dasharray:5 4;
    class A,B,C,D client;
    class E,F,G endpoint;
    class H note;
```

### Message flow

1. Client က SignalR connection မှတစ်ဆင့် `SendMessage(user, message)` ကို ခေါ်ပါတယ်။
2. `ChatHub` က username နဲ့ message အလွတ်ဖြစ်မဖြစ် စစ်ဆေးပြီး whitespace ကို ဖြတ်ပါတယ်။
3. Server က `Clients.All.SendAsync(...)` ဖြင့် `ReceiveMessage` event ကို ချိတ်ဆက်ထားသူအားလုံးဆီ broadcast လုပ်ပါတယ်။
4. Client တစ်ခုစီက event ကို လက်ခံပြီး chat UI သို့မဟုတ် terminal မှာ message ကို ပြပါတယ်။

> Message history ကို database ထဲ မသိမ်းထားသောကြောင့် server restart လုပ်လျှင် ယခင် messages မကျန်ပါ။

## Tech stack

| Layer | Technology |
| --- | --- |
| Runtime | .NET 10 |
| Server | ASP.NET Core, SignalR |
| Web clients | ASP.NET Core MVC, JavaScript |
| Console clients | .NET Console, SignalR Client |
| Protocol | WebSockets with SignalR transport fallback |

## Project structure

```text
WebSocket/
├── WebSocket.ChatWebAPI/      # SignalR hub and API server
├── WebSocket.MVCClientA/      # Browser chat client A
├── WebSocket.MVCClientB/      # Browser chat client B
├── WebSocket.ConsoleClientA/  # Terminal chat client A
├── WebSocket.ConsoleClientB/  # Terminal chat client B
└── WebSocket.slnx             # Solution file
```

## Getting started

### Prerequisite

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### 1. Restore dependencies

```powershell
dotnet restore WebSocket.slnx
```

### 2. Start the chat server

```powershell
dotnet run --project WebSocket.ChatWebAPI --launch-profile http
```

Server သည် `http://localhost:5067` တွင် run ပြီး SignalR hub ကို `http://localhost:5067/chatHub` မှ ရယူနိုင်ပါတယ်။

### 3. Start the web clients

Terminal အသစ်နှစ်ခုမှာ အောက်ပါ commands ကို run ပါ။

```powershell
dotnet run --project WebSocket.MVCClientA --launch-profile http
```

```powershell
dotnet run --project WebSocket.MVCClientB --launch-profile http
```

Browser မှာ အောက်ပါ URLs ကို ဖွင့်ပါ။

- Client A — `http://localhost:5270`
- Client B — `http://localhost:5111`

### 4. Optional: start console clients

```powershell
dotnet run --project WebSocket.ConsoleClientA
```

```powershell
dotnet run --project WebSocket.ConsoleClientB
```

နာမည်ထည့်ပြီး message ရိုက်ကာ `Enter` နှိပ်ပါ။ Console chat မှ ထွက်ရန် `/exit` ကို ရိုက်ပါ။

## Notes

- Chat server ကို clients များထက် အရင် start လုပ်ပါ။
- Web clients က connection ပြတ်သွားလျှင် အလိုအလျောက် reconnect ကြိုးစားပါမယ်။
- Demo သည် local development အတွက်ဖြစ်ပြီး authentication, authorization နဲ့ persistent storage မပါသေးပါ။
