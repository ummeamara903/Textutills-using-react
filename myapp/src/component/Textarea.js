import React, { useState } from 'react';

export default function Textarea(props) {
  const [text, setText] = useState('Enter text here');

  const handleUpClick = () => {
    const newText = text.toUpperCase();
    setText(newText);
    console.log('Converted to Uppercase:', newText);
    props.showalert("Converted to uppercase","success")
  };
  const handleLoClick = () => {
    const newText = text.toLowerCase();
    setText(newText);
    console.log('Converted to Lowercase:', newText);
    props.showalert("Converted to lowercase","success")

  };
  const handleSenClick = () => {
    const newText = text[0].toUpperCase()+text;
    setText(newText);
    console.log('Converted to Lowercase:', newText);
    props.showalert("Converted to sentencecase","success")

  };
  const handleclClick = () => {
    const newText = " ";
    setText(newText);
    props.showalert("Text cleared","success")

  };
  const handleOnChange = (event) => {
    setText(event.target.value);
  };
const copytext=()=>{
  var text=document.getElementById("mybox");
  text.select();
  navigator.clipboard.writeText(text.value);
  props.showalert("Copied to clipboard","success");

}
const handleExtraSpace=()=>{
  let newText=text.split(/[ ]+/);
setText(newText.join(" "));
props.showalert("Extraspaces has been removed","success")

}
  return (
    <>
    <div className="container" style={{color: props.mode==='dark' ? 'white':'black'}}>
      <h1>{props.heading}</h1>
      <div className="form-group">
        <textarea className="form-control" id="mybox" rows="8" value={text} style={{backgroundColor: props.mode==='dark' ? 'grey':'white' ,color:props.mode==='dark' ? 'white':'black'}} onChange={handleOnChange}></textarea>
      </div>
      <button className="btn btn-primary  mx-1 my-2" onClick={handleUpClick}>Convert to Uppercase</button>
      <button className="btn btn-primary mx-1 my-2" onClick={handleLoClick}>Convert to Lowercase</button>
      <button className="btn btn-primary mx-1 my-2" onClick={handleSenClick}>Convert to Sentencecase</button>
      <button className="btn btn-primary mx-1 my-2" onClick={handleclClick}>Clear text</button>
      <button className="btn btn-primary mx-1 my-2" onClick={copytext}>Copy text</button>
      <button className="btn btn-primary mx-1 my-2" onClick={handleExtraSpace}>Remove Extra Space</button>

    </div>
    <div className="container my-3" style={{color: props.mode==='light' ? 'black':'white'}}>
      <h2>Text summary </h2>
      <p>{ text.split(" ").length} words and {text.length} characters`</p>
     <p>{0.008 * text.split(" ").length} minutes to read</p>
     <h2>Preview</h2>
     <p>{text.length>0? text:"Enter something to preview"}</p>
    </div>
  </>
  );
}
