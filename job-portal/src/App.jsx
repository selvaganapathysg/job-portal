import { useEffect, useState } from 'react'
import './App.css'
import axios from 'axios'


function App() {
  
  const[jobs,Setjobs] = useState([]);

  
  useEffect(() => {
    axios.get("http://localhost:5114/api/Job")
    .then(response => {
      Setjobs(response.data)
    })
    .catch(result => {
      console.log(result)
    })
  },[])

  return (
    <div>
      <h1> job portal </h1>
      {
        jobs.map(job => (<li key={job.id}>{job.title}</li>))
      }
    </div>
  )
}

export default App
