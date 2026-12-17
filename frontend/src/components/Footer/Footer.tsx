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
            Learn to code like its 2016
          </p>
        </div>

        <div className={s.columns}>
          <div className={s.column}>
            <h3 className={s.columnTitle}>Contacts</h3>
            <nav className={s.columnLinks}>
              <a href="mailto:khouding@tszuk.co.za" className={s.link}>khouding@tszuk.co.za</a>
              <a href="tel:+27810870400" className={s.link}>081 087 0400</a>
            </nav>
          </div>

          <div className={s.column}>
            <h3 className={s.columnTitle}>Company</h3>
            <nav className={s.columnLinks}>
              <a href="#" className={s.link}>About Us</a>
              <a href="#" className={s.link}>Careers</a>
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
