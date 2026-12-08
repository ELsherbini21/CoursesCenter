'use strict';

const state = JSON.parse(document.getElementById('chatData').textContent);
const list = document.getElementById('messages');
const input = document.getElementById('messageInput');
const typing = document.getElementById('typing');
const fileInput = document.getElementById('fileInput');
const recordButton = document.getElementById('recordButton');
const reactions = ['👍', '❤️', '😂', '😮', '👏'];

/** Creates an element. Text is always set with textContent, so messages can never run as HTML. */
function element(tag, className, text) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text !== undefined) node.textContent = text;
    return node;
}

function actionButton(text, title, onClick, className) {
    const button = element('button', className, text);
    button.type = 'button';
    button.title = title;
    button.addEventListener('click', onClick);
    return button;
}

function body(message) {
    const bubble = element('div', 'chat-bubble');
    if (message.type === 'Image') {
        const image = element('img');
        image.src = message.fileUrl;
        image.alt = message.fileName;
        bubble.append(image);
    } else if (message.type === 'Voice') {
        const audio = element('audio');
        audio.controls = true;
        audio.src = message.fileUrl;
        bubble.append(audio);
    } else if (message.type === 'File') {
        const link = element('a', '', `📎 ${message.fileName} (${Math.ceil(message.fileSize / 1024)} KB)`);
        link.href = message.fileUrl;
        link.download = message.fileName;
        bubble.append(link);
    } else {
        bubble.textContent = message.text;
    }
    return bubble;
}

function render(message) {
    const mine = message.senderId === state.userId;
    const wrapper = element('div', `chat-message${mine ? ' mine' : ''}`);
    wrapper.dataset.id = message.id;

    const header = element('div', 'chat-meta');
    header.append(
        element('strong', '', mine ? 'You' : message.senderName),
        element('span', '', new Date(message.sentAt).toLocaleString([], { dateStyle: 'short', timeStyle: 'short' })));

    const footer = element('div', 'chat-meta');
    for (const reaction of message.reactions) {
        footer.append(actionButton(`${reaction.reaction} ${reaction.count}`, 'Toggle reaction',
            () => connection.invoke('React', message.id, reaction.reaction), 'chat-reaction'));
    }
    for (const emoji of reactions) {
        footer.append(actionButton(emoji, 'React', () => connection.invoke('React', message.id, emoji)));
    }
    if (mine || state.isGroupAdmin) {
        footer.append(actionButton('🗑', 'Delete message', () => connection.invoke('DeleteMessage', message.id)));
    }

    wrapper.append(header, body(message), footer);
    return wrapper;
}

const find = id => list.querySelector(`[data-id="${id}"]`);
const scrollToEnd = () => list.scrollTop = list.scrollHeight;

state.messages.forEach(message => list.append(render(message)));
scrollToEnd();

const connection = new signalR.HubConnectionBuilder().withUrl('/chatHub').withAutomaticReconnect().build();

connection.on('ReceiveMessage', message => {
    if (message.groupId !== state.groupId) return;
    list.append(render(message));
    scrollToEnd();
    if (message.senderId !== state.userId) connection.invoke('MarkRead', state.groupId);
});
connection.on('MessageUpdated', message => find(message.id)?.replaceWith(render(message)));
connection.on('MessageDeleted', id => find(id)?.remove());
connection.on('ChatError', message => App.toast(message, 'error'));
connection.on('UserTyping', event => {
    if (event.groupId === state.groupId)
        typing.textContent = event.isTyping ? `${event.userName} is typing...` : ' ';
});

connection.start().catch(() => App.toast('Could not connect to the chat.', 'error'));

let typingTimer;
let isTyping = false;

function setTyping(value) {
    if (isTyping === value || connection.state !== 'Connected') return;
    isTyping = value;
    connection.invoke('Typing', state.groupId, value);
}

input.addEventListener('input', () => {
    setTyping(true);
    clearTimeout(typingTimer);
    typingTimer = setTimeout(() => setTyping(false), 1500);
});

document.getElementById('sendForm').addEventListener('submit', async event => {
    event.preventDefault();
    const text = input.value.trim();
    if (!text || connection.state !== 'Connected') return;

    input.value = '';
    setTyping(false);
    await connection.invoke('SendMessage', state.groupId, text);
});

async function upload(file, name, isVoice) {
    const data = new FormData();
    data.append('groupId', state.groupId);
    data.append('isVoice', isVoice);
    data.append('file', file, name);

    const response = await App.post('/Chat/Upload', data);
    if (!response.ok) {
        const error = await response.json().catch(() => null);
        App.toast(error?.message ?? 'Upload failed.', 'error');
    }
}

fileInput.addEventListener('change', async () => {
    const file = fileInput.files[0];
    if (file) await upload(file, file.name, false);
    fileInput.value = '';
});

let recorder;

recordButton.addEventListener('click', async () => {
    if (recorder?.state === 'recording') {
        recorder.stop();
        return;
    }

    let stream;
    try {
        stream = await navigator.mediaDevices.getUserMedia({ audio: true });
    } catch {
        App.toast('The microphone is not available.', 'error');
        return;
    }

    const chunks = [];
    recorder = new MediaRecorder(stream);
    recorder.addEventListener('dataavailable', event => chunks.push(event.data));
    recorder.addEventListener('stop', async () => {
        stream.getTracks().forEach(track => track.stop());
        recordButton.classList.replace('btn-danger', 'btn-outline-secondary');
        const extension = recorder.mimeType.includes('mp4') ? 'm4a' : recorder.mimeType.includes('ogg') ? 'ogg' : 'webm';
        await upload(new Blob(chunks, { type: recorder.mimeType }), `voice-note.${extension}`, true);
    });

    recorder.start();
    recordButton.classList.replace('btn-outline-secondary', 'btn-danger');
});
