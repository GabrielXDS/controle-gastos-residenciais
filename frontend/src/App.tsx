import { Routes, Route, Navigate } from 'react-router-dom';
import Navbar from './components/Navbar';
import PessoasPage from './pages/PessoasPage';
import CategoriasPage from './pages/CategoriasPage';
import TransacoesPage from './pages/TransacoesPage';
import TotaisPorPessoaPage from './pages/TotaisPorPessoaPage';
import TotaisPorCategoriaPage from './pages/TotaisPorCategoriaPage';

/**
 * Componente raiz da aplicação.
 * Define o layout principal (Navbar + conteúdo) e as rotas.
 */
export default function App() {
  return (
    <>
      <Navbar />
      <div className="container">
        <Routes>
          <Route path="/" element={<Navigate to="/pessoas" replace />} />
          <Route path="/pessoas" element={<PessoasPage />} />
          <Route path="/categorias" element={<CategoriasPage />} />
          <Route path="/transacoes" element={<TransacoesPage />} />
          <Route path="/totais-pessoa" element={<TotaisPorPessoaPage />} />
          <Route path="/totais-categoria" element={<TotaisPorCategoriaPage />} />
        </Routes>
      </div>
    </>
  );
}
