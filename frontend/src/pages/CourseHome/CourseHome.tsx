import { useState } from 'react'
import { Link } from 'react-router-dom'
import CourseMap from '../../components/CourseMap/CourseMap'
import { useCourseContext } from '../../components/AppLayout/AppLayout'
import s from './CourseHome.module.css'

export default function CourseHome() {
  const { course, loading, error } = useCourseContext()
  const [passedChapters, setPassedChapters] = useState<Set<number>>(new Set())

  if (loading) return <div className={s.page}><Placeholder text="loading course…" /></div>
  if (error || !course) return <div className={s.page}><Placeholder text="course not found" /></div>

  const totalChapters = course.chapters.filter(ch => !ch.isLocked).length
  const allLit = import.meta.env.DEV
    ? true
    : passedChapters.size >= totalChapters && totalChapters > 0
  const examRoute = `/courses/${course.id}/exam`

  return (
    <div className={`${s.page} page-enter`}>
      <div className={s.hero}>
        <p className="eyebrow">Course</p>
        <h1>{course.title}</h1>
        <div className={s.headline}>
          <span>{course.progressPct}% complete</span>
          <span>·</span>
          <Link
            to={`/courses/${course.id}/sections/${course.resumeSection}`}
            className={s.resumeLink}
          >
            {course.resumeLabel} →
          </Link>
        </div>
      </div>

      <CourseMap
        chapters={course.chapters}
        courseId={course.id}
        onPassedTestsChange={setPassedChapters}
      />

      {/* Final exam card */}
      <div className={s.examSection}>
        <div className={`${s.examCard} ${allLit ? s.examUnlocked : s.examLocked}`}>
          <div className={s.examLeft}>
            <div className={s.examLabel}>
              {allLit ? 'Final Exam' : 'Final Exam · locked'}
            </div>
            <div className={s.examTitle}>C# Basics — Final Exam</div>
            <div className={s.examDesc}>
              {allLit
                ? '3 case studies. 5 steps each. 100% required. This is the certification.'
                : `Complete all ${totalChapters} chapter tests to unlock.`}
            </div>
          </div>
          <div className={s.examRight}>
            {allLit ? (
              <Link to={examRoute} className={s.examBtn}>
                Begin exam →
              </Link>
            ) : (
              <span className={s.examProgress}>
                {passedChapters.size}/{totalChapters} chapters
              </span>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}

function Placeholder({ text }: { text: string }) {
  return (
    <div style={{ display: 'grid', placeItems: 'center', flex: 1, fontFamily: 'var(--font-mono)', fontSize: 12, color: 'var(--text-faint)' }}>
      {text}
    </div>
  )
}
