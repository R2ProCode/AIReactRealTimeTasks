import { createContext, useContext, useEffect, useState } from 'react';
import axios from 'axios';
import Spinner from './Components/Spinner';

const AuthContext = createContext();

export const AuthContextComponent = ({ children }) => {
    const [user, setUser] = useState(null);
    const [isLoading, setIsLoading] = useState(true);

    useEffect(() => {
        const loadUser = async () => {
            try {
                const { data } = await axios.get('/api/account/getcurrentuser');
                setUser(data || null);
            } finally {
                setIsLoading(false);
            }
        };
        loadUser();
    }, []);

    if (isLoading) return <Spinner />;

    return <AuthContext.Provider value={{ user, setUser }}>{children}</AuthContext.Provider>;
};

export const useAuth = () => useContext(AuthContext);
