import './App.css';
import Navbar from './component/Navbar';
import Alert from './component/Alert';
import Textarea from './component/Textarea';
import Aboutus from './component/Aboutus';
import React, { useState } from 'react';
{/*
import {
  BrowserRouter as Router,
  Routes,
  Route,
} from 'react-router-dom';
 */}




function App() {
  const [mode, setmode] = useState('light'); // Whether dark mode is enabled or not
  const [alert, setalert] = useState(null);

  const showalert = (message, type) => {
    setalert({ msg: message, type: type });
    setTimeout(() => {
      setalert(null);
    }, 2000);
  };
const removebodyclasses =()=>{
  document.body.classList.remove('bg-light')  
  document.body.classList.remove('bg-dark')  
  document.body.classList.remove('bg-primary')
  document.body.classList.remove('bg-danger')
  document.body.classList.remove('bg-success')
  document.body.classList.remove('bg-warning')

}
  const togglemode = (cls) => {
    removebodyclasses();
    console.log(cls)
    document.body.classList.add('bg-' +cls)
    if (mode === 'light') {
    
      setmode('dark');
      document.body.style.backgroundColor = 'grey';
      showalert('Dark mode has been enabled', 'Success');
      document.title = 'Textutils - Dark Mode';
    } else {
      setmode('light');
      document.body.style.backgroundColor = 'white';
      showalert('Light mode has been enabled', 'Success');
      document.title = 'Textutils - Light Mode';
    }
  };

  return (
    <>
     { /*<Router>*/}
        {/* Navbar */}
        <Navbar
          title="Textutils"
          abouttext="AboutTextutils"
          home="Home"
          mode={mode}
          togglemode={togglemode}
        />

        {/* Alert Component */}
        <Alert alert={alert} />

        {/* Routes */}
        <div className="container my-3">
          {/* <Routes>
            <Route
              path="/"
              element={ */}
                <Textarea
                  heading="Try Textuttils-Word Counter,Character counter ,Lowercase to Uppercase ,Uppercase to Lowercase"
                  mode={mode}
                  togglemode={togglemode}
                  showalert={showalert}
                /></div>
              {/* }
            /> */}
            {/* <Route path="/aboutus" element={<Aboutus />} />
          </Routes> */}
        
      {/* </Router> */}
      <Aboutus  mode={mode}/>
    </>
  );
}

export default App;
