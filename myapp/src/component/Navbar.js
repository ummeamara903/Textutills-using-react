import React from 'react';
import PropTypes from 'prop-types';
//import { Link } from 'react-router-dom';

export default function Navbar(props) {
  return (
    <nav className={`navbar navbar-expand-lg navbar-${props.mode} bg-${props.mode}`}>
      <div className="container-fluid">
        {/* Navbar Brand */}
        <a className="navbar-brand" href="/">
          {props.title}
        </a>

        {/* Navbar Toggler for Mobile View */}
        <button
          className="navbar-toggler"
          type="button"
          data-bs-toggle="collapse"
          data-bs-target="#navbarSupportedContent"
          aria-controls="navbarSupportedContent"
          aria-expanded="false"
          aria-label="Toggle navigation"
        >
          <span className="navbar-toggler-icon"></span>
        </button>

        {/* Navbar Links and Content */}
        <div className="collapse navbar-collapse" id="navbarSupportedContent">
          <ul className="navbar-nav me-auto mb-2 mb-lg-0">
            {/* Home Link */}
            <li className="nav-item">
              <a className="nav-link " aria-current="page" href="/">
                {props.home}
              </a>
            </li>

            {/* About Us Link */}
            <li className="nav-item">
              <a className="nav-link" href="/">
                {props.abouttext}
              </a>
            </li>
          </ul>
             <div className="d-flex">
              <div className="bg-primary rounded mx-2" onClick={()=>{props.togglemode('primary')}} 
              style={{height:'30px', width:'30px',cursor:'pointer'}}></div>
             
             <div className="bg-danger rounded mx-2" onClick={()=>{props.togglemode('danger')}} 
              style={{height:'30px', width:'30px',cursor:'pointer'}}></div>
             
             <div className="bg-success rounded mx-2" onClick={()=>{props.togglemode('success')}} 
              style={{height:'30px', width:'30px',cursor:'pointer'}}></div>
             
             <div className="bg-warning rounded mx-2" onClick={()=>{props.togglemode('warning')}} 
              style={{height:'30px', width:'30px',cursor:'pointer'}}></div>
            
             <div className="bg-light rounded mx-2" onClick={()=>{props.togglemode('light')}} 
              style={{height:'30px', width:'30px',cursor:'pointer'}}></div>
             
             <div className="bg-dark rounded mx-2" onClick={()=>{props.togglemode('dark')}} 
              style={{height:'30px', width:'30px',cursor:'pointer'}}></div>
              </div>
          {/* Dark Mode Toggle */ }
          {/* <div className={`form-check form-switch text-${props.mode === 'light' ? 'dark' : 'light'}`}>
            <input
              className="form-check-input"
              type="checkbox"
              onClick={()=>{props.togglemode(null)}}
              id="flexSwitchCheckDefault"
            /> 
            <label className="form-check-label" htmlFor="flexSwitchCheckDefault">
              Toggle Mode
            </label>
          </div>*/}
        </div>
      </div>
    </nav>
  );
}

// PropTypes for Type Checking
Navbar.propTypes = {
  title: PropTypes.string.isRequired,
  abouttext: PropTypes.string.isRequired,
  home: PropTypes.string.isRequired,
  togglemode: PropTypes.func.isRequired,
  mode: PropTypes.string.isRequired,
};

// Default Props for Fallback Values
Navbar.defaultProps = {
  title: 'Set Title Here',
  abouttext: 'About Text Here',
  home: 'Home',
};
