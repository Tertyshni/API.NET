const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5234/hubs/notifications")
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveChatMessage", (message, roomName, isGlobal) => {
    if (isGlobal) {
        addLog(`[Global] ${message}`, "global");
    } else if (roomName === "Room1") {
        addLog(`[Room1] ${message}`, "room1");
    } else if (roomName === "Room2") {
        addLog(`[Room2] ${message}`, "room2");
    }
});

connection.on("RecieveSystemMessage", message => {
    addLog(`[System] ${message}`, "system");
});

async function joinRoom(roomName) {
    try {
        await connection.invoke("JoinRoom", roomName);
    } catch (error) {
        console.error(error);
        alert("Could not join the room.");
    }
}

document.getElementById("connectToRoom1").addEventListener("click", () => joinRoom("Room1"));
document.getElementById("connectToRoom2").addEventListener("click", () => joinRoom("Room2"));

function addLog(message, type) {
    const li = document.createElement("li");
    li.className = type;
    li.textContent = `${new Date().toLocaleTimeString()} - ${message}`;
    document.getElementById("messageList").appendChild(li);
}

async function start() {
    try {
        await connection.start();
        document.getElementById("status").textContent = "Connected to server";
        addLog("Connection with server created", "system");
    } catch (error) {
        console.error(error);
        document.getElementById("status").textContent = "Connection failed. Retrying...";
        setTimeout(start, 5000);
    }
}

connection.onreconnected(() => {
    document.getElementById("status").textContent = "Connected to server";
    addLog("Connection restored. Please join a room again.", "system");
});

start();
