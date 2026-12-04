import { Link } from 'react-router-dom'
import s from './Footer.module.css'

export default function Footer() {
  return (
    <footer className={s.footer}>
      <div className={s.inner}>
        <div className={s.brand}>
          <Link to="/" className={s.logo} aria-label="khouding home">
            khoud<span className={s.cursor} aria-hidden="true" />ng
          </Link>
          <p className={s.tagline}>
            Master programming with interactive courses designed for real-world success.
          </p>
        </div>

        <div className={s.columns}>
          <div className={s.column}>
            <h3 className={s.columnTitle}>Courses</h3>
            <nav className={s.columnLinks}>
              <Link to="/courses" className={s.link}>Language Basics</Link>
              <Link to="/courses" className={s.link}>Data Structures</Link>
              <Link to="/courses" className={s.link}>Advanced Algorithms</Link>
              <Link to="/courses" className={s.link}>Programming Concepts</Link>
            </nav>
          </div>

          <div className={s.column}>
            <h3 className={s.columnTitle}>Resources</h3>
            <nav className={s.columnLinks}>
              <a href="#" className={s.link}>Blog</a>
              <a href="#" className={s.link}>Tutorials</a>
              <a href="#" className={s.link}>Documentation</a>
              <a href="#" className={s.link}>FAQ</a>
            </nav>
          </div>

          <div className={s.column}>
            <h3 className={s.columnTitle}>Company</h3>
            <nav className={s.columnLinks}>
              <a href="#" className={s.link}>About Us</a>
              <a href="#" className={s.link}>Careers</a>
              <a href="#" className={s.link}>Contact</a>
              <a href="#" className={s.link}>Privacy Policy</a>
            </nav>
          </div>
        </div>
      </div>

      <div className={s.bottom}>
        <span className={s.copyright}>
          © {new Date().getFullYear()} khouding. All rights reserved.
        </span>
      </div>
    </footer>
  )
}
