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
  // var text=document.getElementById("mybox");
  // text.select();
  navigator.clipboard.writeText(text);
  document.getSelection().removeAllRanges(); //it will copy text without slecting the text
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
      <h1 className='my-2'>{props.heading}</h1>
      <div className="form-group">
        <textarea className="form-control" id="mybox" rows="8" value={text} style={{backgroundColor: props.mode==='dark' ? 'blue':'white' ,color:props.mode==='dark' ? 'white':'black'}} onChange={handleOnChange}></textarea>
      </div>
      <button  disabled={text.length===0} className="btn btn-primary  mx-1 my-1" onClick={handleUpClick}>Convert to Uppercase</button>
      <button  disabled={text.length===0} className="btn btn-primary mx-1 my-1" onClick={handleLoClick}>Convert to Lowercase</button>
      <button  disabled={text.length===0} className="btn btn-primary mx-1 my-1" onClick={handleSenClick}>Convert to Sentencecase</button>
      <button  disabled={text.length===0} className="btn btn-primary mx-1 my-1" onClick={handleclClick}>Clear text</button>
      <button disabled={text.length===0} className="btn btn-primary mx-1 my-1" onClick={copytext}>Copy text</button>
      <button disabled={text.length===0} className="btn btn-primary mx-1 my-1" onClick={handleExtraSpace}>Remove Extra Space</button>

    </div>
    <div className="container my-3" style={{color: props.mode==='light' ? 'black':'white'}}>
      <h2>Text summary </h2>
      <p>{ text.split(/\s+/).filter((element)=>{return element.length!==0}).length} words and {text.length} characters`</p>
     <p>{0.008 * text.split(" ").filter((element)=>{return element.length!==0}).length} minutes to read</p>
     <h2>Preview</h2>
     <p>{text.length>0? text:"Nothing to preview"}</p>
    </div>
  </>
  );
}
