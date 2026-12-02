import ReactMarkdown from 'react-markdown'
import rehypeHighlight from 'rehype-highlight'
import remarkGfm from 'remark-gfm'
import CodeBlock from '../CodeBlock/CodeBlock'
import s from './CheatPanel.module.css'

interface CheatPanelProps {
  markdown: string
}

// Stable references — outside the component to avoid re-creation on every render
import type { PluggableList } from 'unified'
const rehypePlugins: PluggableList = [rehypeHighlight]
const remarkPlugins: PluggableList = [remarkGfm]
const mdComponents  = { pre: CodeBlock } as const

export default function CheatPanel({ markdown }: CheatPanelProps) {
  return (
    <div className={s.panel}>
      <ReactMarkdown rehypePlugins={rehypePlugins} remarkPlugins={remarkPlugins} components={mdComponents}>
        {markdown}
      </ReactMarkdown>
    </div>
  )
}
