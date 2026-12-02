/**
 * CertMilestone — rendered off-screen, captured by html2canvas.
 * Always mounted inside a visually-hidden container; parent triggers download.
 *
 * Props:
 *   city          — the city unlocked by the chapter ("Graz")
 *   regionTitle   — the region name ("The Toolkit")
 *   chapterTitle  — chapter title ("Operators & Arithmetic")
 *   studentName   — display name ("Ayanda Gabuza")
 *   litProvinces  — Set of province names that are currently done
 *   date          — ISO date string
 */

import mapData from '../../data/austriaMap.json'
import s from './CertMilestone.module.css'

// Province name → chapter number, to look up which are lit
const PROVINCE_TO_CHAPTER: Record<string, number> = {
  'Oberösterreich':   1,
  'Niederösterreich': 2,
  'Steiermark':       3,
  'Tirol':            4,
  'Kärnten':          5,
  'Salzburg':         6,
  'Burgenland':       7,
  'Vorarlberg':       8,
  'Wien':             9,
}

interface CertMilestoneProps {
  city:         string
  regionTitle:  string
  chapterTitle: string
  studentName:  string
  litProvinces: Set<string>
  date:         string
}

export default function CertMilestone({
  city,
  regionTitle,
  chapterTitle,
  studentName,
  litProvinces,
  date,
}: CertMilestoneProps) {
  const litCount = litProvinces.size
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
      <div className={s.eyebrow}>{chapterTitle} · milestone</div>

      {/* Headline */}
      <div className={s.headline}>
        I unlocked <em className={s.city}>{city}.</em>
      </div>

      {/* Map */}
      <div className={s.mapwrap}>
        <svg viewBox="0 0 760 500" className={s.svg}>
          {mapData.provinces.map(prov => {
            const isLit = litProvinces.has(prov.name)
            return (
              <path
                key={prov.name}
                className={isLit ? s.provDone : s.provFog}
                d={prov.d}
              />
            )
          })}
        </svg>
      </div>

      {/* Footer */}
      <div className={s.footer}>
        <span className={s.footerLeft}>
          {litCount} of 9 regions lit
        </span>
        <span className={s.footerRight}>
          {studentName} · {formattedDate}
        </span>
      </div>

      {/* khouding.com */}
      <div className={s.site}>khouding.com</div>
    </div>
  )
}
