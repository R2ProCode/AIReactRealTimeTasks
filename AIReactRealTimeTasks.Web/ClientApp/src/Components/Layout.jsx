import { Link, Outlet } from 'react-router-dom';
import { useAuth } from '../AuthContext';

const Layout = () => {
    const { user } = useAuth();

    return (
        <>
            <nav className="topbar">
                <Link to="/" className="brand">Tasks</Link>
                <div className="links">
                    {user ? <Link to="/logout">Log out</Link> : <>
                        <Link to="/login">Login</Link>
                        <Link to="/signup">Sign Up</Link>
                    </>}
                </div>
            </nav>
            <main>
                <Outlet />
            </main>
        </>
    );
};

export default Layout;
