import { Link, useLocation } from 'react-router-dom'
import s from './NotFound.module.css'

export default function NotFound() {
  const location = useLocation()

  return (
    <div className={s.page}>
      <div className={s.inner}>
        <h1 className={s.heading}>404</h1>
        <p className={s.message}>Page not found</p>
        <p className={s.path}>{location.pathname}</p>
        <div className={s.actions}>
          <Link to="/" className={s.homeBtn}>Go home</Link>
          <Link to="/courses" className={s.coursesBtn}>Browse courses</Link>
        </div>
      </div>
    </div>
  )
}
