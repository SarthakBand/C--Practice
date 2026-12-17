import { useEffect } from 'react';
import '../node_modules/bootstrap/dist/css/bootstrap.min.css'
import axios from "axios";


function Dashboard(){
    const [emps, setEmps] = useState([]);

    // Below is .NET Web API URL 
    const url = "http://localhost:5130/api/emps";

    const getLatest = ()=>{
        axios.get(url).then((result)=>{
            setEmps(result.data);
        })
    }

    useEffect(()=>{
        getLatest();
    },[])

    const AddRecord = ()=>{
        axios.post(url,emp)
    }
}
