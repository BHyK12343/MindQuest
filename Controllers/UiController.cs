using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MindQuest.Controllers;

[ApiController]
public class UiController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("/")]
    [Produces("text/html")]
    public IActionResult Index()
    {
        var html = """
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>MindQuest — Тесты</title>
    <style>
        body { font-family: system-ui, sans-serif; background: #f4f7fb; margin: 0; padding: 24px; color: #1f2937; }
        .container { max-width: 760px; margin: 0 auto; }
        h1 { color: #4f46e5; margin-bottom: 4px; }
        .card { background: #fff; border-radius: 14px; padding: 20px; margin-bottom: 18px; box-shadow: 0 4px 16px rgba(0,0,0,0.06); }
        input, select, button { padding: 10px 12px; border-radius: 8px; border: 1px solid #d1d5db; font-size: 14px; }
        button { background: #4f46e5; color: #fff; border: none; cursor: pointer; }
        button:hover { background: #4338ca; }
        button.secondary { background: #e5e7eb; color: #111827; }
        .row { display: flex; gap: 10px; flex-wrap: wrap; margin-bottom: 10px; }
        .question { margin-bottom: 14px; padding-bottom: 10px; border-bottom: 1px solid #eef2f7; }
        .option { display: block; margin: 6px 0; cursor: pointer; }
        .result { background: #eef2ff; border-left: 4px solid #4f46e5; padding: 12px 16px; border-radius: 8px; margin-top: 10px; }
        .history-item { padding: 10px 0; border-bottom: 1px solid #eef2f7; }
        .muted { color: #6b7280; font-size: 13px; }
        .hidden { display: none; }
    </style>
</head>
<body>
<div class="container">
    <h1>MindQuest</h1>
    <p class="muted">Пройдите психологический тест и посмотрите историю в личном кабинете</p>

    <div class="card">
        <h3>Вход / Регистрация</h3>
        <div class="row">
            <input id="login" placeholder="Логин" value="testuser" />
            <input id="password" type="password" placeholder="Пароль" value="Password123" />
        </div>
        <div class="row">
            <button onclick="login()">Войти</button>
            <button class="secondary" onclick="register()">Зарегистрироваться</button>
            <button class="secondary" onclick="logout()">Выйти</button>
        </div>
        <div id="authStatus" class="muted"></div>
    </div>

    <div class="card">
        <h3>Прохождение теста</h3>
        <div class="row">
            <label>ID теста: <input id="testId" type="number" value="1" style="width:80px" /></label>
            <button onclick="loadTest()">Загрузить тест</button>
        </div>
        <div id="testContent"></div>
        <button id="submitBtn" class="hidden" onclick="submitAttempt()">Отправить ответы</button>
        <div id="attemptResult"></div>
    </div>

    <div class="card">
        <h3>История прохождений</h3>
        <button onclick="loadHistory()">Обновить историю</button>
        <div id="historyContent" class="muted">Нажмите «Обновить историю»</div>
    </div>
</div>

<script>
    let token = localStorage.getItem('mq_token') || '';
    const statusEl = document.getElementById('authStatus');
    if (token) statusEl.innerText = 'Токен найден. Можно работать.';

    async function register() {
        const login = document.getElementById('login').value;
        const password = document.getElementById('password').value;
        const res = await fetch('/auth/register', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ login, password })
        });
        const text = await res.text();
        statusEl.innerText = res.ok ? 'Регистрация успешна, теперь войдите.' : 'Ошибка регистрации: ' + text;
    }

    async function login() {
        const login = document.getElementById('login').value;
        const password = document.getElementById('password').value;
        const res = await fetch('/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ login, password })
        });
        if (!res.ok) {
            statusEl.innerText = 'Ошибка входа: ' + await res.text();
            return;
        }
        const data = await res.json();
        token = data.token || data.Token;
        localStorage.setItem('mq_token', token);
        statusEl.innerText = 'Вы вошли. Токен сохранён.';
        await loadHistory();
    }

    function logout() {
        token = '';
        localStorage.removeItem('mq_token');
        statusEl.innerText = 'Вы вышли.';
        document.getElementById('historyContent').innerText = 'Нажмите «Обновить историю»';
    }

    async function loadTest() {
        if (!token) return statusEl.innerText = 'Сначала войдите.';
        const id = document.getElementById('testId').value;
        const res = await fetch(`/tests/${id}`, {
            headers: { 'Authorization': 'Bearer ' + token }
        });
        if (!res.ok) {
            document.getElementById('testContent').innerHTML =
                `<div class="muted">Не удалось загрузить тест ${id} (${res.status}). Проверьте, что создан TestsController.</div>`;
            return;
        }
        const test = await res.json();
        let html = `<h4>${test.title}</h4><p class="muted">${test.description || ''}</p>`;
        for (const q of test.questions) {
            html += `<div class="question"><b>${q.text}</b>`;
            for (const o of q.options) {
                html += `<label class="option"><input type="radio" name="q_${q.id}" value="${o.id}" /> ${o.text}</label>`;
            }
            html += `</div>`;
        }
        document.getElementById('testContent').innerHTML = html;
        document.getElementById('submitBtn').classList.remove('hidden');
        document.getElementById('attemptResult').innerHTML = '';
    }

    async function submitAttempt() {
        if (!token) return statusEl.innerText = 'Сначала войдите.';
        const id = document.getElementById('testId').value;
        const answers = [];
        const names = new Set([...document.querySelectorAll('#testContent input[type=radio]')].map(r => r.name));

        for (const name of names) {
            const selected = document.querySelector(`input[name="${name}"]:checked`);
            if (!selected) return alert('Ответьте на все вопросы');
            answers.push({
                questionId: parseInt(name.replace('q_', ''), 10),
                optionId: parseInt(selected.value, 10)
            });
        }

        const res = await fetch(`/tests/${id}/attempts`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Authorization': 'Bearer ' + token },
            body: JSON.stringify({ answers })
        });
        const data = await res.json().catch(() => ({}));
        if (!res.ok) {
            document.getElementById('attemptResult').innerHTML =
                `<div class="result">Ошибка: ${data.error || res.status}</div>`;
            return;
        }

        document.getElementById('attemptResult').innerHTML = `
            <div class="result">
                <h4>${data.testTitle}</h4>
                <p><b>Балл:</b> ${data.totalScore} из ${data.maxScore}</p>
                <p><b>Интерпретация:</b> ${data.interpretationTitle || '—'}</p>
                <p>${data.interpretationDescription || ''}</p>
                ${data.interpretationRecommendation ? `<p><b>Рекомендация:</b> ${data.interpretationRecommendation}</p>` : ''}
            </div>`;
        await loadHistory();
    }

    async function loadHistory() {
        if (!token) return;
        const res = await fetch('/users/me/attempts', {
            headers: { 'Authorization': 'Bearer ' + token }
        });
        const box = document.getElementById('historyContent');
        if (!res.ok) {
            box.innerHTML = `<span class="muted">Не удалось получить историю (${res.status})</span>`;
            return;
        }
        const list = await res.json();
        if (!list.length) {
            box.innerHTML = '<span class="muted">Прохождений пока нет</span>';
            return;
        }
        box.innerHTML = list.map(a => `
            <div class="history-item">
                <b>${a.testTitle}</b> — ${a.totalScore}/${a.maxScore}
                <div class="muted">${a.interpretationTitle || ''} • ${new Date(a.completedAt).toLocaleString()}</div>
            </div>`).join('');
    }
</script>
</body>
</html>
""";
        return Content(html, "text/html; charset=utf-8");
    }
}