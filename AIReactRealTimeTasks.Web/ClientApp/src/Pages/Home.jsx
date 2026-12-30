import { useEffect, useRef, useState } from 'react';
import { HttpTransportType, HubConnectionBuilder } from '@microsoft/signalr';
import { useAuth } from '../AuthContext';
import Spinner from '../Components/Spinner';
import '../Styles/home.css';

const Home = () => {
    const [tasks, setTasks] = useState([]);
    const [title, setTitle] = useState('');
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState('');
    const connectionRef = useRef(null);
    const { user } = useAuth();

    useEffect(() => {
        const connection = new HubConnectionBuilder()
            .withUrl('/hubs/tasks', { skipNegotiation: true, transport: HttpTransportType.WebSockets })
            .withAutomaticReconnect()
            .build();
        connectionRef.current = connection;
        let isClosing = false;

        const showError = () => {
            if (isClosing) return;
            setIsLoading(false);
            setError('Live updates disconnected. Reload the page.');
        };

        const loadTasks = async () => {
            setTasks(await connection.invoke('GetOpen'));
            setIsLoading(false);
        };
        const refresh = () => loadTasks().catch(showError);

        connection.on('tasksChanged', refresh);
        connection.onreconnected(refresh);
        connection.onclose(showError);
        const started = connection.start().then(loadTasks).catch(showError);

        return () => {
            isClosing = true;
            started.finally(() => connection.stop());
        };
    }, []);

    const invoke = async (method, argument) => {
        setError('');
        try {
            await connectionRef.current.invoke(method, argument);
            return true;
        } catch {
            setError('That didn’t work. Try again.');
            return false;
        }
    };

    const onAddSubmit = async (e) => {
        e.preventDefault();
        if (await invoke('Add', title)) setTitle('');
    };

    const getButton = ({ id, handledBy, user: handler }) => {
        if (!handledBy) {
            return <button className="btn" onClick={() => invoke('Claim', id)}>I’m doing this!</button>;
        }
        if (handledBy === user.id) {
            return <button className="btn done" onClick={() => invoke('Complete', id)}>I’m done!</button>;
        }
        return <button className="btn taken" disabled>{handler.firstName} {handler.lastName} is doing this one</button>;
    };

    return (
        <>
            <h1 className="headline">Open tasks</h1>

            <form onSubmit={onAddSubmit} className="composer">
                <input value={title} onChange={e => setTitle(e.target.value)} placeholder="What needs doing?" aria-label="Task title" maxLength={200} required />
                <button type="submit" className="btn primary">Add Task</button>
            </form>

            {error && <p className="error" role="alert">{error}</p>}

            {isLoading ? <Spinner /> : (
                <table className="tasks">
                    <thead>
                        <tr><th>Task</th><th>Status</th></tr>
                    </thead>
                    <tbody>
                        {tasks.map(task => (
                            <tr key={task.id} className={task.handledBy === user.id ? 'mine' : ''}>
                                <td>{task.title}</td>
                                <td>{getButton(task)}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
            {!isLoading && !error && tasks.length === 0 && <p className="empty">Nothing left. Add the next one above.</p>}
        </>
    );
};

export default Home;
