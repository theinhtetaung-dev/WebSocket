"use strict";

const chatApp = document.getElementById("chatApp");

if (chatApp) {
    const status = document.getElementById("connectionStatus");
    const statusText = status.querySelector("span");
    const form = document.getElementById("messageForm");
    const userName = document.getElementById("userName");
    const messageInput = document.getElementById("messageInput");
    const sendButton = document.getElementById("sendButton");
    const messages = document.getElementById("messages");
    const errorMessage = document.getElementById("errorMessage");

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(chatApp.dataset.hubUrl)
        .withAutomaticReconnect([0, 2000, 5000, 10000])
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    connection.on("ReceiveMessage", addMessage);
    connection.onreconnecting(handleReconnecting);
    connection.onreconnected(handleReconnected);
    connection.onclose(handleClosed);
    form.addEventListener("submit", sendMessage);

    function setStatus(text, state) {
        statusText.textContent = text;
        status.className = "status status-" + state;
        sendButton.disabled = state !== "connected";
    }

    function addMessage(sender, text) {
        const emptyState = document.getElementById("emptyState");

        if (emptyState) {
            emptyState.remove();
        }

        const isOwnMessage = sender === userName.value.trim();
        const row = document.createElement("article");
        const avatar = document.createElement("span");
        const content = document.createElement("div");
        const meta = document.createElement("div");
        const author = document.createElement("strong");
        const time = document.createElement("time");
        const bubble = document.createElement("div");
        const body = document.createElement("p");

        row.className = isOwnMessage ? "message-row message-row-own" : "message-row";
        avatar.className = isOwnMessage ? "avatar message-avatar avatar-purple" : "avatar message-avatar avatar-blue";
        avatar.textContent = sender.charAt(0).toUpperCase();
        content.className = "message-content";
        meta.className = "message-meta";
        author.textContent = isOwnMessage ? "You" : sender;
        time.textContent = new Date().toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" });
        bubble.className = "message-bubble";
        body.textContent = text;

        meta.append(author, time);
        bubble.appendChild(body);
        content.append(meta, bubble);
        row.append(avatar, content);
        messages.appendChild(row);
        messages.scrollTop = messages.scrollHeight;
    }

    function handleReconnecting() {
        setStatus("Reconnecting...", "connecting");
    }

    function handleReconnected() {
        errorMessage.textContent = "";
        setStatus("Connected", "connected");
    }

    function handleClosed() {
        setStatus("Disconnected", "disconnected");
    }

    async function sendMessage(event) {
        event.preventDefault();

        const sender = userName.value.trim();
        const text = messageInput.value.trim();

        if (!sender || !text) {
            return;
        }

        try {
            errorMessage.textContent = "";
            await connection.invoke("SendMessage", sender, text);
            messageInput.value = "";
            messageInput.focus();
        } catch (error) {
            errorMessage.textContent = "Message could not be sent. Check the connection and try again.";
            console.error(error);
        }
    }

    function handleConnectionStarted() {
        errorMessage.textContent = "";
        setStatus("Connected", "connected");
        messageInput.focus();
    }

    function handleConnectionError(error) {
        setStatus("Server unavailable", "disconnected");
        errorMessage.textContent = "Could not connect to the chat API. Retrying in 5 seconds...";
        console.error(error);
        window.setTimeout(startConnection, 5000);
    }

    function startConnection() {
        connection.start()
            .then(handleConnectionStarted)
            .catch(handleConnectionError);
    }

    startConnection();
}
