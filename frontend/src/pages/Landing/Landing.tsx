import { Link } from 'react-router-dom'
import { useAuth } from '../../context/AuthContext'
import s from './Landing.module.css'

const COURSES = [
  {
    id:          'csharp-basics',
    title:       'C# Basics',
    lang:        'C#',
    domain:      'Systems',
    level:       'Beginner',
    description: 'Variables, control flow, methods, arrays and collections. The full foundation, drilled to fluency.',
    chapters:    9,
    sections:    47,
    gradient:    'linear-gradient(135deg, #1a0a3e 0%, #6c47d9 100%)',
    status:      'available' as const,
  },
  {
    id:          'csharp-classes',
    title:       'C# Classes & Objects',
    lang:        'C#',
    domain:      'Systems',
    level:       'Intermediate',
    description: 'Object-oriented design in C#. Classes, inheritance, interfaces, and patterns.',
    chapters:    8,
    sections:    40,
    gradient:    'linear-gradient(135deg, #2d0a1e 0%, #a0255a 100%)',
    status:      'soon' as const,
  },
  {
    id:          'java-basics',
    title:       'Java Basics',
    lang:        'Java',
    domain:      'Systems',
    level:       'Beginner',
    description: 'The same spine as C# Basics, in Java. Finishing C# tells you exactly how this will feel.',
    chapters:    9,
    sections:    45,
    gradient:    'linear-gradient(135deg, #1a0f00 0%, #c97b2a 100%)',
    status:      'soon' as const,
  },
  {
    id:          'python-basics',
    title:       'Python Basics',
    lang:        'Python',
    domain:      'Scripting',
    level:       'Beginner',
    description: 'Variables to functions in Python. Clean, readable, drilled until it sticks.',
    chapters:    9,
    sections:    45,
    gradient:    'linear-gradient(135deg, #001a0f 0%, #2a9e63 100%)',
    status:      'soon' as const,
  },
]

const CATEGORIES = [
  {
    title:    'Language Basics',
    desc:     'Master the fundamentals of a programming language from scratch.',
    courses:  4,
    hours:    120,
  },
  {
    title:    'Data Structures',
    desc:     'Learn essential data structures for efficient problem solving.',
    courses:  3,
    hours:    80,
  },
  {
    title:    'Advanced Algorithms',
    desc:     'Deep dive into complex algorithms and computational thinking.',
    courses:  2,
    hours:    100,
  },
  {
    title:    'Programming Concepts',
    desc:     'Advanced paradigms: OOP, functional patterns, and software design.',
    courses:  3,
    hours:    90,
  },
]

const FEATURES = [
  {
    title: 'Interactive coding',
    desc:  'Practice directly in your browser with real-time feedback and auto-grading.',
  },
  {
    title: 'It grades your code',
    desc:  'Hidden tests run your work like a judge. No partial credit for guessing.',
  },
  {
    title: 'Certificates',
    desc:  'Earn certificates upon completion to show what you actually know.',
  },
  {
    title: 'Your pace',
    desc:  'Self-paced, nothing locked. Jump around, come back, pick up where you left off.',
  },
  {
    title: 'A real standard',
    desc:  'Textbook-depth content. Finish a course and you can actually use the skill.',
  },
  {
    title: 'The map fills in',
    desc:  'Your progress is visualised as a world map — only real work lights it up.',
  },
]

export default function Landing() {
  const { user } = useAuth()

  return (
    <div className={s.page}>

      {/* ── Hero ──────────────────────────────────────────────────────────── */}
      <section className={s.hero}>
        <div className={s.heroOverlay} />
        <div className={s.heroContent}>
          <h1 className={s.heroSlogan}>
            Learn to Code,<br />Build Your Future
          </h1>
          <p className={s.heroSub}>
            Master programming from basics to advanced topics with interactive
            lessons, real-world projects, and a grading system that tells the truth.
          </p>
          <div className={s.heroCta}>
            <Link to="/courses" className={s.ctaPrimary}>Explore Courses</Link>
            <Link to={user ? '/courses/csharp-basics' : '/auth/register'} className={s.ctaSecondary}>
              {user ? 'Continue learning' : 'Start free trial'}
            </Link>
          </div>

          {/* Stats row */}
          <div className={s.stats}>
            <div className={s.stat}>
              <span className={s.statNum}>9</span>
              <span className={s.statLabel}>Chapters</span>
            </div>
            <div className={s.statDivider} />
            <div className={s.stat}>
              <span className={s.statNum}>47</span>
              <span className={s.statLabel}>Sections</span>
            </div>
            <div className={s.statDivider} />
            <div className={s.stat}>
              <span className={s.statNum}>536</span>
              <span className={s.statLabel}>Problems</span>
            </div>
          </div>
        </div>
      </section>

      {/* ── Categories ────────────────────────────────────────────────────── */}
      <section className={s.section} id="categories">
        <div className={s.sectionInner}>
          <div className={s.sectionHead}>
            <h2 className={s.sectionTitle}>Explore Categories</h2>
            <p className={s.sectionSub}>Choose your learning path from our comprehensive curriculum</p>
          </div>
          <div className={s.categoryGrid}>
            {CATEGORIES.map(cat => (
              <Link to="/courses" key={cat.title} className={s.categoryCard}>
                <h3 className={s.categoryTitle}>{cat.title}</h3>
                <p className={s.categoryDesc}>{cat.desc}</p>
                <div className={s.categoryMeta}>
                  <span>{cat.courses} courses</span>
                  <span>{cat.hours}+ hours</span>
                </div>
              </Link>
            ))}
          </div>
        </div>
      </section>

      {/* ── Courses ───────────────────────────────────────────────────────── */}
      <section className={s.section} id="courses">
        <div className={s.sectionInner}>
          <div className={s.sectionHead}>
            <h2 className={s.sectionTitle}>Popular Courses</h2>
            <p className={s.sectionSub}>Top-rated courses loved by students</p>
          </div>
          <div className={s.courseGrid}>
            {COURSES.map(course => (
              course.status === 'available' ? (
                <Link key={course.id} to={`/courses/${course.id}`} className={s.courseCard}>
                  <div className={s.courseCover} style={{ background: course.gradient }}>
                    <span className={s.coverLang}>{course.lang}</span>
                    <span className={s.coverTitle}>{course.title}</span>
                  </div>
                  <div className={s.courseBody}>
                    <div className={s.courseMeta}>
                      <span className={s.courseDomain}>{course.domain}</span>
                      <span className={s.courseLevel}>{course.level}</span>
                    </div>
                    <h3 className={s.courseTitle}>{course.title}</h3>
                    <p className={s.courseDesc}>{course.description}</p>
                    <div className={s.courseFoot}>
                      <span className={s.courseStats}>{course.chapters} ch · {course.sections} sec</span>
                      <span className={s.courseCta}>Start free →</span>
                    </div>
                  </div>
                </Link>
              ) : (
                <div key={course.id} className={`${s.courseCard} ${s.courseCardSoon}`}>
                  <div className={s.courseCover} style={{ background: course.gradient, opacity: 0.5 }}>
                    <span className={s.coverLang}>{course.lang}</span>
                    <span className={s.coverTitle}>{course.title}</span>
                  </div>
                  <div className={s.courseBody}>
                    <div className={s.courseMeta}>
                      <span className={s.courseDomain}>{course.domain}</span>
                      <span className={s.courseLevel}>{course.level}</span>
                      <span className={s.soonBadge}>soon</span>
                    </div>
                    <h3 className={s.courseTitle}>{course.title}</h3>
                    <p className={s.courseDesc}>{course.description}</p>
                  </div>
                </div>
              )
            ))}
          </div>
        </div>
      </section>

      {/* ── Why Us ────────────────────────────────────────────────────────── */}
      <section className={s.section} id="why" style={{ background: 'var(--surface)' }}>
        <div className={s.sectionInner}>
          <div className={s.sectionHead}>
            <h2 className={s.sectionTitle}>Why Choose khouding?</h2>
            <p className={s.sectionSub}>Everything you need to actually learn programming</p>
          </div>
          <div className={s.featureGrid}>
            {FEATURES.map(f => (
              <div key={f.title} className={s.featureCard}>
                <h3 className={s.featureTitle}>{f.title}</h3>
                <p className={s.featureDesc}>{f.desc}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ── CTA banner ────────────────────────────────────────────────────── */}
      <section className={s.cta}>
        <div className={s.ctaInner}>
          <h2 className={s.ctaTitle}>Start Learning Today</h2>
          <p className={s.ctaDesc}>Join students already building real skills on khouding.</p>
          <Link to={user ? '/courses' : '/auth/register'} className={s.ctaBannerBtn}>
            {user ? 'Continue learning' : 'Get started for free'}
          </Link>
        </div>
      </section>

    </div>
  )
}
