import { useNavigate } from 'react-router-dom'
import s from './MobileProblemBlock.module.css'

// Shown instead of the coding screen on phones: problem solving needs a
// larger viewport, so the editor never mounts on small screens.
export default function MobileProblemBlock({ onClose }: { onClose?: () => void }) {
  const navigate = useNavigate()

  return (
    <div className={s.overlay} role="dialog" aria-modal="true" aria-live="polite">
      <div className={s.card}>
        <p className={s.message}>
          Solving problems is only possible on bigger screens
        </p>
        <button
          className="btn btn--primary"
          onClick={() => (onClose ? onClose() : navigate(-1))}
        >
          Close
        </button>
      </div>
    </div>
  )
}
