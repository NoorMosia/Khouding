import { useEffect } from 'react'
import { Outlet, useLocation } from 'react-router-dom'
import Nav from '../Nav/Nav'
import Footer from '../Footer/Footer'
import s from './Layout.module.css'

export default function Layout() {
  const { pathname } = useLocation()

  // Course pages: AppLayout owns the sidebar and renders Nav inside its own
  // scroll container, so the navbar scrolls with course content.
  const courseZone = /^\/courses\/[^/]+(\/sections\/[^/]+)?$/.test(pathname)

  // Full-viewport workbenches: Nav stays as static chrome above the screen.
  const workbench =
    pathname.includes('/problems/') ||
    pathname.includes('/tests/') ||
    /\/exam\/?$/.test(pathname)

  // Every navigation lands smoothly at the top of the page scroller.
  const reduceMotion = typeof window !== 'undefined'
    && window.matchMedia('(prefers-reduced-motion: reduce)').matches

  useEffect(() => {
    const el = document.querySelector('[data-nav-scroll="page"]') as HTMLElement | null
    const behavior: ScrollBehavior = reduceMotion ? 'auto' : 'smooth'
    if (el) el.scrollTo({ top: 0, behavior })
    else window.scrollTo({ top: 0, behavior })
  }, [pathname, reduceMotion])

  return (
    <div className={s.layout}>
      <main className={s.main}>
        {courseZone ? (
          <Outlet />
        ) : workbench ? (
          <>
            <Nav />
            <Outlet />
          </>
        ) : (
          <div className={s.scroll} data-nav-scroll="page">
            <Nav />
            <Outlet />
            <Footer />
          </div>
        )}
      </main>
    </div>
  )
}
