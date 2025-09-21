import React from 'react'
import Navbar from './components/Navbar/Navbar'
import { Routes, Route } from "react-router-dom";
import Home from './Pages/Home/Home'
import Coin from './Pages/Coin/Coin'
import SignUp from "./Pages/SignUp/SignUp";
import SignIn from "./Pages/SignIn/SignIn";
import Profile from "./Pages/Profile/Profile";
import PriceAlert from "./Pages/PriceAlert/PriceAlert";
import Feedback from './Pages/Feedback/Feedback';
import OrderBook from './Pages/OrderBook/OrderBook';
import AdminDashboard from "./Pages/Admin/Admin";


const App = () => {
  return (
    <div className='app'>
      <Navbar/>
    <Routes>
      <Route path="/signup" element={<SignUp />} />
      <Route path="/signin" element={<SignIn />} />
      <Route path="/profile" element={<Profile />} />
      <Route path="/price-alerts" element={<PriceAlert />} />
      <Route path="/orderbook" element={<OrderBook />} />
      <Route path="/admin" element={<AdminDashboard />} />
      <Route path='/' element={<Home/>}/>
      <Route path='coin/:coinId' element={<Coin/>}/>
      <Route path="/feedback" element={<Feedback />} />
    </Routes>
    </div>
  )
}

export default App
