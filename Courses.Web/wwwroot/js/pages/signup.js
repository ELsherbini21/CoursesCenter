'use strict';

const password = document.getElementById('Password');
const confirmPassword = document.getElementById('ConfirmPassword');
const advice = document.getElementById('passwordAdvice');
const bar = document.getElementById('passwordBar');
const text = document.getElementById('passwordText');
const role = document.getElementById('Role');
let timer;

// The course list matters only for teachers.
const toggleCourse = () => document.getElementById('courseField').hidden = role.value !== 'Teacher';
role.addEventListener('change', toggleCourse);
toggleCourse();

async function analyze() {
    if (password.value.length < 4) {
        advice.hidden = true;
        return;
    }

    const response = await App.post('/Ai/AnalyzePassword', { password: password.value });
    if (!response.ok) return; // for example: too many requests

    const result = await response.json();
    advice.hidden = false;
    bar.style.width = `${(result.score + 1) * 20}%`;
    bar.className = `progress-bar bg-${result.score <= 1 ? 'danger' : result.score === 2 ? 'warning' : 'success'}`;
    text.textContent = `${result.label}. ${result.feedback}${result.fromAi ? ' (AI advice)' : ''}`;
}

// Wait until the user stops typing before asking.
password.addEventListener('input', () => {
    clearTimeout(timer);
    timer = setTimeout(analyze, 900);
});

document.getElementById('generatePassword').addEventListener('click', async () => {
    const response = await App.post('/Ai/GeneratePassword');
    if (!response.ok) return App.toast('Please wait a moment and try again.', 'error');

    const result = await response.json();
    password.value = confirmPassword.value = result.password;
    password.type = confirmPassword.type = 'text'; // so the user can copy it
    analyze();
});
