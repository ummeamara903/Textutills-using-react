import React from 'react'

export default function Alert(props) {
    const captialize=(word)=>{
       const lower=word.toLowerCase();
       return lower.charAt(0).toUpperCase()+lower.slice(1);
    }
  return (
props.alert && <div className={`alert alert-${props.alert.type}  alert-dismissible fade show`}style={{backgroundColor:'green', color:'darkgreen'}} role="alert">
  <strong>{captialize(props.alert.type)}</strong> :{props.alert.msg}
</div>
  )
}
