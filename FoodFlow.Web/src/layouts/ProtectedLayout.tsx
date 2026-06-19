import { BarChart3, Boxes, ChefHat, ClipboardList, Layers3, Link2, LogOut, Menu, Package, ShoppingBag, Store, Utensils, X } from 'lucide-react'
import { useState, type ReactNode } from 'react'
import { Navigate, NavLink, Outlet } from 'react-router-dom'
import { useSession } from '../auth/useSession'

export function ProtectedLayout() {
  const { token, company, user, signOut } = useSession()
  const [menuOpen, setMenuOpen] = useState(false)
  const companyName = company?.name ?? 'FoodFlow Manager'
  const userName = user?.name ?? 'Usuario'

  if (!token) {
    return <Navigate to="/login" replace />
  }

  return (
    <div className="app-shell">
      {menuOpen && <button className="mobile-menu-backdrop" type="button" aria-label="Fechar menu" onClick={() => setMenuOpen(false)} />}
      <aside className={menuOpen ? 'sidebar open' : 'sidebar'}>
        <div className="sidebar-header">
          <div className="brand">
            <div className="brand-mark">
              <Utensils size={22} />
            </div>
            <div>
              <strong>FoodFlow</strong>
              <span>Manager</span>
            </div>
          </div>
          <div className="sidebar-company">
            <div className="avatar">{initials(companyName)}</div>
            <div>
              <strong>{companyName}</strong>
              <span>{userName}</span>
            </div>
          </div>
        </div>
        <nav className="nav-list" onClick={() => setMenuOpen(false)}>
          <span className="nav-group-label">Operacao</span>
          <NavItem to="/" icon={<BarChart3 size={18} />} label="Dashboard" />
          <NavItem to="/orders" icon={<ClipboardList size={18} />} label="Pedidos" />
          <NavItem to="/orders/new" icon={<ShoppingBag size={18} />} label="Novo pedido" />
          <NavItem to="/kitchen" icon={<ChefHat size={18} />} label="Cozinha" />
          <span className="nav-group-label">Catalogo</span>
          <NavItem to="/products" icon={<Package size={18} />} label="Produtos" />
          <NavItem to="/categories" icon={<Layers3 size={18} />} label="Categorias" />
          <NavItem to="/stock" icon={<Boxes size={18} />} label="Estoque" />
          <span className="nav-group-label">Conexoes</span>
          <NavItem to="/integrations" icon={<Link2 size={18} />} label="Integracoes" />
        </nav>
        <div className="sidebar-footer">
          <button className="ghost-button" type="button" onClick={signOut}>
            <LogOut size={18} />
            Sair
          </button>
        </div>
      </aside>

      <div className="workspace">
        <header className="topbar">
          <button className="icon-button mobile-only" type="button" onClick={() => setMenuOpen((value) => !value)} title="Menu" aria-label="Menu">
            {menuOpen ? <X size={20} /> : <Menu size={20} />}
          </button>
          <div className="topbar-company">
            <Store size={18} />
            <div>
              <strong>{companyName}</strong>
              <span>{userName}</span>
            </div>
          </div>
          <div className="topbar-actions">
            <div className="user-summary">
              <strong>{userName}</strong>
              <span>{user?.role ?? 'Admin'}</span>
            </div>
            <button className="icon-button" type="button" onClick={signOut} title="Sair" aria-label="Sair">
              <LogOut size={19} />
            </button>
          </div>
        </header>
        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

function NavItem({ to, icon, label }: { to: string; icon: ReactNode; label: string }) {
  return (
    <NavLink to={to} end={to === '/'} className={({ isActive }) => (isActive ? 'nav-item active' : 'nav-item')}>
      {icon}
      <span>{label}</span>
    </NavLink>
  )
}

function initials(value: string) {
  return value
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase())
    .join('')
}
