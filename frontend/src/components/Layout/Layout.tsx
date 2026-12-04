import { Outlet, useLocation } from 'react-router-dom'
import Nav from '../Nav/Nav'
import Footer from '../Footer/Footer'
import s from './Layout.module.css'

export default function Layout() {
  const { pathname } = useLocation()
  
  // Pages that use AppLayout (sidebar) should not render footer here
  // This includes /courses/:id and anything under it (sections, exam, etc.)
  const isAppZone = 
    pathname.includes('/problems/') ||
    pathname.includes('/tests/') ||
    /^\/courses\/[^/]+/.test(pathname) // /courses/:id and all sub-paths
  
  const hideFooter = 
    pathname.includes('/problems/') || 
    pathname.includes('/tests/') ||
    /^\/courses\/[^/]+/.test(pathname)

  return (
    <div className={s.layout}>
      <Nav />
      <main className={s.main}>
        {isAppZone ? (
          <Outlet />
        ) : (
          <div className={s.scroll}>
            <Outlet />
            {!hideFooter && <Footer />}
          </div>
        )}
      </main>
    </div>
  )
}
