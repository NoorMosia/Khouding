/**
 * CertComplete — exam certificate, rendered off-screen, captured by html2canvas.
 * Always mounted inside a visually-hidden container; parent triggers download.
 *
 * Props:
 *   courseTitle   — "C# Basics"
 *   studentName   — display name ("Ayanda Gabuza")
 *   date          — ISO date string
 */

import mapData from '../../data/austriaMap.json'
import s from './CertComplete.module.css'

interface CertCompleteProps {
  courseTitle:  string
  studentName:  string
  date:         string
}

export default function CertComplete({
  courseTitle,
  studentName,
  date,
}: CertCompleteProps) {
  const formattedDate = new Date(date).toLocaleDateString('en-ZA', {
    year: 'numeric', month: 'long', day: 'numeric',
  })

  return (
    <div className={s.card}>
      {/* Inner frame */}
      <div className={s.frame} />

      {/* Logo */}
      <div className={s.logo}>
        khoud<span className={s.cursor} />ng
      </div>

      {/* Eyebrow */}
      <div className={s.eyebrow}>Course complete</div>

      {/* Headline */}
      <h1 className={s.headline}>{courseTitle}</h1>

      <div className={s.rule} />

      {/* Map (all provinces lit) */}
      <div className={s.mapwrap}>
        <svg viewBox="0 0 760 500" className={s.svg}>
          {mapData.provinces.map(prov => (
            <path
              key={prov.name}
              className={s.provDone}
              d={prov.d}
            />
          ))}
        </svg>
      </div>

      {/* Byline */}
      <div className={s.byline}>
        Completed by <strong>{studentName}</strong>
      </div>

      {/* Footer signature */}
      <div className={s.sig}>
        <div className={s.line}>{formattedDate}</div>
        <div className={s.seal}>
          Kiro<br />Labs
        </div>
      </div>

      {/* khouding.com */}
      <div className={s.site}>khouding.com</div>
    </div>
  )
}
