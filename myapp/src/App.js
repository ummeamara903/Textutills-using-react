import './App.css';
import {
  BrowserRouter as Router,
  Routes,
  Route,
} from 'react-router-dom';

import Navbar from './component/Navbar';
import Alert from './component/Alert';
import Textarea from './component/Textarea';
import Aboutus from './component/Aboutus';
import React, { useState } from 'react';

function App() {
  const [mode, setmode] = useState('light'); // Whether dark mode is enabled or not
  const [alert, setalert] = useState(null);

  const showalert = (message, type) => {
    setalert({ msg: message, type: type });
    setTimeout(() => {
      setalert(null);
    }, 2000);
  };

  const togglemode = () => {
    if (mode === 'light') {
      setmode('dark');
      document.body.style.backgroundColor = 'grey';
      showalert('Dark mode has been enabled', 'Success');
      document.title = 'Textutills - Dark Mode';
       /*  setInterval(()=>{
              document.title='Textuttile is amazing'
         },2000)
        
         setInterval(()=>{
              document.title='Download textuttil right now '
         },1500)*/
    } else {
      setmode('light');
      document.body.style.backgroundColor = 'white';
      showalert('Light mode has been enabled', 'Success');
      document.title = 'Textutills - Light Mode';
    }
  };

  return (
    <>
      <div>
       

       

        {/* Router Configuration */}
        <Router>
           {/* Navbar */}
        <Navbar
          title="Textutills"
          abouttext="About Textutills"
          home="Home"
          mode={mode}
          togglemode={togglemode}
        />
         
          <Routes>
            {/* Alert */}
         <Alert alert={alert} />
            {/* Default Route */}
            <Route
              path="/"
              element={
                <Textarea
                  heading="Write Something Here"
                  mode={mode}
                  togglemode={togglemode}
                  showalert={showalert}
                />
              }
            />

            {/* About Us Route */}
            <Route path exact ="/aboutus" element={<Aboutus />} />
          </Routes>
        </Router>
      </div>
    </>
  );
} 

export default App;
