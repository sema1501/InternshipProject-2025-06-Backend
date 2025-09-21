import React, { useContext } from 'react'
import './Navbar.css'
import logo from '../../assets/roobit.svg'
import { CoinContext } from '../../context/CoinContext'
import { Link, useNavigate } from 'react-router-dom'
import { useTheme } from '../../context/ThemeContext'

const Navbar = () => {
  const {setCurrency, currency} = useContext(CoinContext)
  const navigate = useNavigate()
  const { isDark, toggleTheme } = useTheme()
  
  const currencyHandler = (event) => {
    switch (event.target.value){
      case "usd": {
        setCurrency({name:"usd", symbol:"$"});
        break;
      }
      case "eur": {
        setCurrency({name:"eur", symbol:"â‚¬"});
        break;
      }
      case "try": {
        setCurrency({name:"try", symbol:"â‚º"});
        break;
      }
      default: {
        setCurrency({name:"try", symbol:"â‚º"});
        break;
      }
    }
  }

  return (
    <div className='navbar'>
      <Link to={''}>
      <img src={logo} alt="" className='logo' />
      </Link>
      
      <ul>
        <Link to={'/'}><li>Home</li></Link>
        <Link to={'/feedback'}><li>Feedback</li></Link>
      </ul>
      
      <div className="nav-right">
        <select 
          onChange={currencyHandler} 
          className="currency-selector"
          value={currency.name}
        >
          <option value="try">â‚º TRY</option>
          <option value="usd">$ USD</option>
          <option value="eur">â‚¬ EUR</option>
        </select>
        <button 
          className="theme-toggle" 
          onClick={toggleTheme}
          title={isDark ? 'Light Mode' : 'Dark Mode'}
        >
          <span className="theme-toggle-icon">
            {isDark ? 'â˜€ï¸' : 'ğŸŒ™'}
          </span>
        </button>
        <button onClick={() => navigate('/signup')}>Kayıt Ol</button>
        <button onClick={() => navigate('/signin')}>Giriş Yap</button>
      </div>
    </div>
  )
}

export default Navbar


