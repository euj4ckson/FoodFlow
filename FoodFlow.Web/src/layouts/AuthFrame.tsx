import { Utensils } from 'lucide-react'
import type { ReactNode } from 'react'

export function AuthFrame({ title, children }: { title: string; children: ReactNode }) {
  return (
    <main className="auth-page">
      <section className="auth-panel">
        <div className="brand large">
          <div className="brand-mark">
            <Utensils size={24} />
          </div>
          <div>
            <strong>FoodFlow Manager</strong>
            <span>{title}</span>
          </div>
        </div>
        {children}
      </section>
    </main>
  )
}
