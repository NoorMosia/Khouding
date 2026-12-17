import { useEffect, useRef, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useTheme } from '../../context/ThemeContext'
import { useAuth } from '../../context/AuthContext'
import s from './Nav.module.css'

export default function Nav({ drawerOpen, onDrawerToggle }: {
  drawerOpen?: boolean
  onDrawerToggle?: () => void
}) {
  const { theme, toggle } = useTheme()
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [menuOpen, setMenuOpen] = useState(false)
  const menuRef = useRef<HTMLDivElement>(null)
  const avatarRef = useRef<HTMLButtonElement>(null)
  const location = useLocation()

  useEffect(() => {
    function handleClick(e: MouseEvent) {
      if (
        menuRef.current &&
        !menuRef.current.contains(e.target as Node) &&
        !avatarRef.current?.contains(e.target as Node)
      ) {
        setMenuOpen(false)
      }
    }
    document.addEventListener('mousedown', handleClick)
    return () => document.removeEventListener('mousedown', handleClick)
  }, [])

  useEffect(() => { setMenuOpen(false) }, [location.pathname])

  // Scroll-aware navbar: scrolls away with page content, slides back in on
  // any upward scroll. Page scrollers are marked data-nav-scroll="page".
  const [floating, setFloating] = useState(false)
  const [shown, setShown] = useState(false)

  useEffect(() => {
    const NAV_H = 68
    let lastY = 0
    function onScroll(e: Event) {
      const t = e.target
      if (!(t instanceof Element)) return
      if (t.getAttribute('data-nav-scroll') !== 'page') return
      const y = t.scrollTop
      const dy = y - lastY
      lastY = y
      if (y <= NAV_H) {
        setFloating(false)
        setShown(false)
        return
      }
      setFloating(true)
      if (dy > 0) {
        setShown(false)
        setMenuOpen(false)
      } else if (dy < 0) {
        setShown(true)
      }
    }
    window.addEventListener('scroll', onScroll, { capture: true, passive: true })
    return () => window.removeEventListener('scroll', onScroll, { capture: true })
  }, [])

  async function handleLogout() {
    await logout()
    navigate('/')
  }

  const initials = user
    ? (user.displayName.trim()[0] ?? user.email[0] ?? '?').toUpperCase()
    : '?'

  const navClass = [
    s.nav,
    floating ? s.float : '',
    floating && shown ? s.show : '',
  ].filter(Boolean).join(' ')

  return (
    <div className={s.anchor}>
    <nav className={navClass} role="navigation" aria-label="Main navigation">
      <div className={s.inner}>
        {/* Logo */}
        <Link
          to="/"
          className={`${s.logo} ${onDrawerToggle ? s.logoInDrawer : ''}`}
          aria-label="khouding home"
        >
          khoud<span className={s.cursor} aria-hidden="true" />ng
        </Link>

        {/* Mobile course menu */}
        {onDrawerToggle && (
          <button
            className={`${s.burger} ${drawerOpen ? s.open : ''}`}
            onClick={onDrawerToggle}
            aria-label="Course contents"
            aria-expanded={drawerOpen ?? false}
          >
            <span className={s.burgerBars} aria-hidden="true" />
          </button>
        )}

        {/* Centre nav links */}
        <div className={s.links}>
          <Link to="/courses" className={s.navLink}>Courses</Link>
        </div>

        {/* Right side */}
        <div className={s.right}>
          {user ? (
            <>
              <button
                ref={avatarRef}
                className={`${s.avatar} ${menuOpen ? s.open : ''}`}
                onClick={() => setMenuOpen(o => !o)}
                aria-label="Account menu"
                aria-expanded={menuOpen}
                aria-haspopup="true"
              >
                {initials}
              </button>

              <div
                ref={menuRef}
                className={`${s.menu} ${menuOpen ? s.show : ''}`}
                role="menu"
              >
                <div className={s.menuWho}>
                  <div className={s.menuName}>{user.displayName}</div>
                  <div className={s.menuEmail}>{user.email}</div>
                </div>

                <div className={s.menuGroup}>Navigate</div>
                <Link to="/courses" className={s.menuItem} role="menuitem">My courses</Link>
                <Link to="/courses/csharp-basics" className={s.menuItem} role="menuitem">
                  C# Basics <span className={s.menuTiny}>· active</span>
                </Link>

                <hr className={s.menuDivider} />

                <div className={s.menuGroup}>You</div>
                <Link to="/profile" className={s.menuItem} role="menuitem">Account &amp; profile</Link>
                <span className={`${s.menuItem} ${s.soon}`} role="menuitem" aria-disabled="true">
                  Badges &amp; shield (soon)
                </span>

                <hr className={s.menuDivider} />

                <div className={s.menuGroup}>Appearance</div>
                <div className={s.menuTheme}>
                  <button
                    className={`${s.menuThemeBtn} ${theme === 'dark' ? s.activeTheme : ''}`}
                    onClick={() => theme === 'light' && toggle()}
                  >
                    Dark
                  </button>
                  <button
                    className={`${s.menuThemeBtn} ${theme === 'light' ? s.activeTheme : ''}`}
                    onClick={() => theme === 'dark' && toggle()}
                  >
                    Light
                  </button>
                </div>

                <hr className={s.menuDivider} />

                <button className={s.menuItem} role="menuitem" onClick={handleLogout}>
                  Log out
                </button>
              </div>
            </>
          ) : (
            <>
              <Link to="/auth/login" className={s.loginBtn}>Log in</Link>
              <Link to="/auth/register" className={s.signupBtn}>Sign up</Link>
            </>
          )}
        </div>
      </div>
    </nav>
    </div>
  )
}
