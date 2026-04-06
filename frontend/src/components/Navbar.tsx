import { NavLink } from 'react-router-dom';

/**
 * Componente de navegação principal.
 * Exibe links para todas as seções do sistema.
 */
export default function Navbar() {
  return (
    <nav className="navbar">
      <NavLink to="/" className="navbar-brand">Controle de Gastos</NavLink>
      <NavLink to="/pessoas" className={({ isActive }) => isActive ? 'active' : ''}>Pessoas</NavLink>
      <NavLink to="/categorias" className={({ isActive }) => isActive ? 'active' : ''}>Categorias</NavLink>
      <NavLink to="/transacoes" className={({ isActive }) => isActive ? 'active' : ''}>Transações</NavLink>
      <NavLink to="/totais-pessoa" className={({ isActive }) => isActive ? 'active' : ''}>Totais por Pessoa</NavLink>
      <NavLink to="/totais-categoria" className={({ isActive }) => isActive ? 'active' : ''}>Totais por Categoria</NavLink>
    </nav>
  );
}
