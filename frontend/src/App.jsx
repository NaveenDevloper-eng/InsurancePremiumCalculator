import React, { useState, useEffect } from 'react'
import { calculatePremium } from './api'
import './styles.css'

const OCCUPATIONS = [
  'Cleaner',
  'Doctor',
  'Author',
  'Farmer',
  'Mechanic',
  'Florist',
  'Other',
]

export default function App() {
  const [name, setName] = useState('')
  const [ageNext, setAgeNext] = useState('')
  const [dob, setDob] = useState('')
  const [occupation, setOccupation] = useState('')
  const [deathCover, setDeathCover] = useState('')
  const [result, setResult] = useState(null)
  const [error, setError] = useState(null)
  const [loading, setLoading] = useState(false)

  const allFilled = () => {
    return (
      name.trim() &&
      ageNext.toString().trim() &&
      dob.trim() &&
      occupation.trim() &&
      deathCover.toString().trim()
    )
  }

  useEffect(() => {
    if (!allFilled()) return

    const payload = {
      name: name.trim(),
      ageNextBirthday: parseInt(ageNext, 10),
      dateOfBirth: dob.trim(),
      usualOccupation: occupation,
      deathSumInsured: parseFloat(deathCover),
    }

    setLoading(true)
    setError(null)
    calculatePremium(payload)
      .then((r) => setResult(r))
      .catch((e) => setError((e && e.message) || 'Error'))
      .finally(() => setLoading(false))
  }, [occupation])

  const handleManualCalculate = async () => {
    if (!allFilled()) {
      setError('Please fill in all fields')
      return
    }

    const payload = {
      name: name.trim(),
      ageNextBirthday: parseInt(ageNext, 10),
      dateOfBirth: dob.trim(),
      usualOccupation: occupation,
      deathSumInsured: parseFloat(deathCover),
    }

    setLoading(true)
    setError(null)
    try {
      const r = await calculatePremium(payload)
      setResult(r)
    } catch (e) {
      setError(e.message)
      setResult(null)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="app-root">
      <header className="site-header">
        <div className="brand">
          <div className="logo">🛡️</div>
          <div>
            <h1>Insurance Premium Calculator</h1>
            <p className="tag">Quickly estimate monthly death premiums</p>
          </div>
        </div>
      </header>

      <main className="container">
        <section className="card form-card">
          <form className="form-grid" onSubmit={(e) => { e.preventDefault(); handleManualCalculate(); }}>
            <div className="form-group">
              <label>Name</label>
              <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Full name" />
            </div>

            <div className="form-group">
              <label>Age Next Birthday</label>
              <input value={ageNext} onChange={(e) => setAgeNext(e.target.value)} type="number" min="0" />
            </div>

            <div className="form-group">
              <label>Date of Birth (mm/YYYY)</label>
              <input value={dob} onChange={(e) => setDob(e.target.value)} placeholder="02/1985" />
            </div>

            <div className="form-group">
              <label>Usual Occupation</label>
              <select value={occupation} onChange={(e) => setOccupation(e.target.value)}>
                <option value="">-- choose occupation --</option>
                {OCCUPATIONS.map((o) => (
                  <option key={o} value={o}>{o}</option>
                ))}
              </select>
              <small className="helper">Changing occupation triggers calculation when form is complete.</small>
            </div>

            <div className="form-group">
              <label>Death - Sum Insured</label>
              <input value={deathCover} onChange={(e) => setDeathCover(e.target.value)} type="number" min="0" placeholder="e.g. 100000" />
            </div>

            <div className="form-actions">
              <button className="btn primary" type="submit" disabled={loading}> {loading ? 'Calculating...' : 'Calculate'}</button>
              <button type="button" className="btn ghost" onClick={() => { setName(''); setAgeNext(''); setDob(''); setOccupation(''); setDeathCover(''); setResult(null); setError(null); }}>Reset</button>
            </div>
          </form>

          {error && <div className="alert error">{error}</div>}
        </section>

        <aside className="card result-card">
          <h3>Results</h3>
          {!result && <p className="muted">No calculation yet. Fill the form and press Calculate.</p>}
          {result && (
            <div className="result-body">
              <div className="result-row"><span>Monthly Premium</span><strong>₹ {result.monthlyPremium}</strong></div>
              <div className="result-row"><span>Annual Premium</span><strong>₹ {result.annualPremium}</strong></div>
              <div className="result-row"><span>Occupation Rating</span><strong>{result.occupationRating} (factor: {result.occupationFactor})</strong></div>
              <div className="result-row"><span>Age Used</span><strong>{result.ageUsed}</strong></div>
            </div>
          )}
        </aside>
      </main>

      <footer className="site-footer">
        <small>© {new Date().getFullYear()} Insurance Calculator • Simple demo UI</small>
      </footer>
    </div>
  )
}
