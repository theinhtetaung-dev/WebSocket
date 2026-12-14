"use strict";

const chatApp = document.getElementById("chatApp");

if (chatApp) {
    const status = document.getElementById("connectionStatus");
    const form = document.getElementById("messageForm");
    const userName = document.getElementById("userName");
    const messageInput = document.getElementById("messageInput");
    const sendButton = document.getElementById("sendButton");
    const messages = document.getElementById("messages");
    const emptyState = document.getElementById("emptyState");
    const errorMessage = document.getElementById("errorMessage");

    const setStatus = (text, state) => {
        status.textContent = text;
        status.className = `status status-${state}`;
        sendButton.disabled = state !== "connected";
    };

    const addMessage = (sender, text) => {
        emptyState?.remove();
        const item = document.createElement("article");
        item.className = sender === userName.value.trim() ? "message message-own" : "message";

        const author = document.createElement("strong");
        author.textContent = sender;
        const body = document.createElement("p");
        body.textContent = text;

        item.append(author, body);
        messages.appendChild(item);
        messages.scrollTop = messages.scrollHeight;
    };

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(chatApp.dataset.hubUrl)
        .withAutomaticReconnect([0, 2000, 5000, 10000])
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    connection.on("ReceiveMessage", addMessage);
    connection.onreconnecting(() => setStatus("Reconnecting...", "connecting"));
    connection.onreconnected(() => {
        errorMessage.textContent = "";
        setStatus("Connected", "connected");
    });
    connection.onclose(() => setStatus("Disconnected", "disconnected"));

    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        const sender = userName.value.trim();
        const text = messageInput.value.trim();

        if (!sender || !text) return;

        try {
            errorMessage.textContent = "";
            await connection.invoke("SendMessage", sender, text);
            messageInput.value = "";
            messageInput.focus();
        } catch (error) {
            errorMessage.textContent = "Message could not be sent. Check the connection and try again.";
            console.error(error);
        }
    });

    const start = async () => {
        try {
            await connection.start();
            errorMessage.textContent = "";
            setStatus("Connected", "connected");
            messageInput.focus();
        } catch (error) {
            setStatus("Server unavailable", "disconnected");
            errorMessage.textContent = "Could not connect to the chat API. Retrying in 5 seconds...";
            console.error(error);
            window.setTimeout(start, 5000);
        }
    };

    start();
}
