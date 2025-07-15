import React from 'react'
import Navbar from './components/Navbar/Navbar'
import { Routes, Route } from "react-router-dom";
import Home from './Pages/Home/Home'
import Coin from './Pages/Coin/Coin'
import SignUp from "./Pages/SignUp/SignUp";
import SignIn from "./Pages/SignIn/SignIn";


const App = () => {
  return (
    <div className='app'>
      <Navbar/>
      <Routes>
          <Route path="/signup" element={<SignUp />} />
          <Route path="/signin" element={<SignIn />} />
        <Route path='/' element={<Home/>}/>
        <Route path='coin/:coinId' element={<Coin/>}/>
      </Routes>
    </div>
  )
}

export default App