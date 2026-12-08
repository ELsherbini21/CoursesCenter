'use strict';

const form = document.getElementById('examForm');
const label = document.getElementById('timeLeft');
const timer = document.getElementById('timer');
// The server decides how much time is left; this is only the display.
const deadline = Date.now() + Number(timer.dataset.seconds) * 1000;
let sent = false;

function tick() {
    const left = Math.max(0, Math.round((deadline - Date.now()) / 1000));
    label.textContent = `${String(Math.floor(left / 60)).padStart(2, '0')}:${String(left % 60).padStart(2, '0')}`;
    if (left <= 60) timer.classList.replace('alert-primary', 'alert-danger');
    if (left === 0 && !sent) {
        sent = true;
        form.submit();
    }
}

tick();
setInterval(tick, 1000);

form.addEventListener('submit', async event => {
    event.preventDefault();
    const names = new Set([...form.querySelectorAll('input[type="radio"]')].map(input => input.name));
    const answered = form.querySelectorAll('input[type="radio"]:checked').length;

    const answer = await Swal.fire({
        title: 'Submit the exam?', text: `You answered ${answered} of ${names.size} questions.`,
        icon: 'question', showCancelButton: true, confirmButtonText: 'Submit'
    });
    if (answer.isConfirmed && !sent) {
        sent = true;
        form.submit();
    }
});
