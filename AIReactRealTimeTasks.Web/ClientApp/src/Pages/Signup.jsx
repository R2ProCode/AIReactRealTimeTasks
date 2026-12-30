import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from 'axios';
import '../Styles/auth.css';

const fields = [
    { name: 'firstName', label: 'First Name', type: 'text' },
    { name: 'lastName', label: 'Last Name', type: 'text' },
    { name: 'email', label: 'Email Address', type: 'email' },
    { name: 'password', label: 'Password (8+ characters)', type: 'password', minLength: 8 }
];

const Signup = () => {
    const [userData, setUserData] = useState({ firstName: '', lastName: '', email: '', password: '' });
    const [error, setError] = useState('');
    const [isBusy, setIsBusy] = useState(false);

    const navigate = useNavigate();

    const onTextChange = e => {
        setUserData({ ...userData, [e.target.name]: e.target.value });
        setError('');
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setIsBusy(true);
        try {
            await axios.post('/api/account/signup', userData);
            navigate('/login');
        } catch (err) {
            setError(err.response?.data?.message || 'Something went wrong. Check your details and try again.');
            setIsBusy(false);
        }
    };

    return (
        <form onSubmit={handleSubmit} className="auth">
            <h1>Create account</h1>
            {error && <p className="error" role="alert">{error}</p>}

            {fields.map(({ label, ...field }) => (
                <label key={field.name}>{label}
                    <input {...field} value={userData[field.name]} onChange={onTextChange} required />
                </label>
            ))}

            <button type="submit" className="btn primary" disabled={isBusy}>Sign Up</button>
        </form>
    );
};

export default Signup;
