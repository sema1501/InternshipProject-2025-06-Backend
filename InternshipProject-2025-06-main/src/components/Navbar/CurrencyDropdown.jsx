import React, { useContext, useState } from 'react';
import { CoinContext } from '../../context/CoinContext';
import './CurrencyDropdown.css';

const options = [
  { value: 'try', label: '₺ TRY' },
  { value: 'usd', label: '$ USD' },
  { value: 'eur', label: '€ EUR' }
];

const CurrencyDropdown = () => {
  const { currency, setCurrency } = useContext(CoinContext);
  const [open, setOpen] = useState(false);

  const handleSelect = (option) => {
    setCurrency({ name: option.value, symbol: option.label.split(' ')[0] });
    setOpen(false);
  };

  return (
    <div className="currency-dropdown-container">
      <button
        className="currency-dropdown-btn"
        onClick={() => setOpen((prev) => !prev)}
        aria-haspopup="listbox"
        aria-expanded={open}
      >
        <span>{options.find(o => o.value === currency.name)?.label || '₺ TRY'}</span>
        <span className="currency-dropdown-arrow">▼</span>
      </button>
      {open && (
        <ul className="currency-dropdown-list" role="listbox">
          {options.map(option => (
            <li
              key={option.value}
              className={`currency-dropdown-item${currency.name === option.value ? ' selected' : ''}`}
              onClick={() => handleSelect(option)}
              role="option"
              aria-selected={currency.name === option.value}
            >
              {option.label}
            </li>
          ))}
        </ul>
      )}
    </div>
  );
};

export default CurrencyDropdown;
