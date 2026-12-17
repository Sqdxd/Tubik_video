import { useEffect, useState } from 'react'
import './App.css'

const API = '/api'

export default function App() {
  const [videos, setVideos] = useState([])
  const [user, setUser] = useState(() => JSON.parse(localStorage.getItem('tubik-user') || 'null'))
  const [login, setLogin] = useState('')
  const [password, setPassword] = useState('')
  const [title, setTitle] = useState('')
  const [message, setMessage] = useState('')

  async function loadVideos() {
    const response = await fetch(`${API}/videos`)
    setVideos(await response.json())
  }

  useEffect(() => { loadVideos() }, [])

  async function account(action) {
    const response = await fetch(`${API}/${action}`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ login, password }),
    })
    if (!response.ok) return setMessage(action === 'login' ? 'Проверь логин и пароль.' : await response.text())
    const result = await response.json()
    setUser(result)
    localStorage.setItem('tubik-user', JSON.stringify(result))
    setMessage('')
  }

  async function upload(event) {
    event.preventDefault()
    const file = event.target.elements.file.files[0]
    if (!file) return setMessage('Выбери видеофайл.')
    const data = new FormData()
    data.append('file', file)
    const name = title || file.name
    const response = await fetch(`${API}/videos?login=${encodeURIComponent(user.login)}&title=${encodeURIComponent(name)}`, { method: 'POST', body: data })
    if (!response.ok) return setMessage('Не получилось загрузить видео.')
    setTitle('')
    event.target.reset()
    setMessage('Видео загружено.')
    loadVideos()
  }

  async function vote(videoId, liked) {
    await fetch(`${API}/videos/${videoId}/reaction`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ login: user.login, liked, disliked: !liked }),
    })
    loadVideos()
  }

  async function remove(videoId) {
    await fetch(`${API}/videos/${videoId}?login=${encodeURIComponent(user.login)}`, { method: 'DELETE' })
    loadVideos()
  }

  function logout() {
    setUser(null)
    localStorage.removeItem('tubik-user')
  }

  return <main className="page">
    <header><a className="logo" href="#">Tubik</a>{user && <div>{user.login} <button className="link" onClick={logout}>Выйти</button></div>}</header>

    <section className="welcome"><h1>Государственный видеохостинг</h1></section>

    {user ? <section className="box">
      <h2>Загрузить видео</h2>
      <form onSubmit={upload}>
        <input placeholder="Название видео" value={title} onChange={event => setTitle(event.target.value)} />
        <input name="file" type="file" accept="video/*" />
        <button>Загрузить</button>
      </form>
      {message && <p className="message">{message}</p>}
    </section> : <section className="box">
      <h2>Вход или регистрация</h2>
      <form onSubmit={event => { event.preventDefault(); account('login') }}>
        <input placeholder="Логин" value={login} onChange={event => setLogin(event.target.value)} required />
        <input placeholder="Пароль" type="password" value={password} onChange={event => setPassword(event.target.value)} required />
        <button>Войти</button>
        <button type="button" className="secondary" onClick={() => account('register')}>Регистрация</button>
      </form>
      {message && <p className="message">{message}</p>}
    </section>}

    <section className="feed"><h2>Видео</h2>
      {videos.length === 0 && <p className="hint">Пока видео нет.</p>}
      {videos.map(video => <article className="video" key={video.id}>
        {video.url ? <video src={video.url} controls /> : <div className="empty-video">Загрузи первое видео</div>}
        <h3>{video.title}</h3>
        <p className="hint">Автор: {video.author}</p>
        <div className="actions">
          <button className="secondary" disabled={!user} onClick={() => vote(video.id, true)}>Лайк {video.likes}</button>
          <button className="secondary" disabled={!user} onClick={() => vote(video.id, false)}>Дизлайк {video.dislikes}</button>
          {user?.role === 'admin' && <button className="danger" onClick={() => remove(video.id)}>Удалить</button>}
        </div>
      </article>)}
    </section>
  </main>
}
