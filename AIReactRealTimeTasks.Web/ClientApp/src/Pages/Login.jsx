import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import axios from 'axios';
import { useAuth } from '../AuthContext';
import '../Styles/auth.css';

const Login = () => {
    const [showPassword, setShowPassword] = useState(false);
    const [userData, setUserData] = useState({ email: '', password: '' });
    const [error, setError] = useState('');
    const [isBusy, setIsBusy] = useState(false);

    const navigate = useNavigate();
    const { setUser } = useAuth();

    const onTextChange = e => {
        setUserData({ ...userData, [e.target.name]: e.target.value });
        setError('');
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setIsBusy(true);
        try {
            const { data } = await axios.post('/api/account/login', userData);
            if (data) {
                setUser(data);
                navigate('/');
            } else {
                setError('Invalid email or password.');
            }
        } catch {
            setError('Something went wrong. Try again.');
        } finally {
            setIsBusy(false);
        }
    };

    const { email, password } = userData;

    return (
        <form onSubmit={handleSubmit} className="auth">
            <h1>Sign in</h1>
            {error && <p className="error" role="alert">{error}</p>}

            <label>Email Address
                <input onChange={onTextChange} value={email} type="email" name="email" required />
            </label>
            <label htmlFor="password">Password</label>
            <div className="password">
                <input onChange={onTextChange} value={password} type={showPassword ? 'text' : 'password'} name="password" id="password" required />
                <button type="button" className="btn" onClick={() => setShowPassword(!showPassword)}>{showPassword ? 'Hide' : 'Show'}</button>
            </div>

            <button type="submit" className="btn primary" disabled={isBusy}>Login</button>
            <p>Don’t have an account? <Link to="/signup">Sign Up</Link></p>
        </form>
    );
};

export default Login;
