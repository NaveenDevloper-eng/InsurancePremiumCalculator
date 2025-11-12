import React, { useState, useEffect } from 'react'
import { calculatePremium } from './api'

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

  // Helper to check all fields populated
  const allFilled = () => {
    return (
      name.trim() &&
      ageNext.trim() &&
      dob.trim() &&
      occupation.trim() &&
      deathCover.trim()
    )
  }

  // Trigger calculation when occupation changes and all other fields are filled
  useEffect(() => {
    if (!allFilled()) return

    // perform calculation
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
    <div style={{ fontFamily: 'Segoe UI, Arial', padding: 20, maxWidth: 700 }}>
      <h2>Insurance Premium Calculator</h2>
      <div style={{ display: 'grid', gap: 10 }}>
        <label>
          Name (required)
          <input value={name} onChange={(e) => setName(e.target.value)} style={{ width: '100%' }} />
        </label>

        <label>
          Age Next Birthday (required)
          <input value={ageNext} onChange={(e) => setAgeNext(e.target.value)} style={{ width: '100%' }} type="number" />
        </label>

        <label>
          Date of Birth (mm/YYYY) (required)
          <input value={dob} onChange={(e) => setDob(e.target.value)} placeholder="02/1985" style={{ width: '100%' }} />
        </label>

        <label>
          Usual Occupation (required)
          <select value={occupation} onChange={(e) => setOccupation(e.target.value)} style={{ width: '100%' }}>
            <option value="">-- choose occupation --</option>
            {OCCUPATIONS.map((o) => (
              <option key={o} value={o}>
                {o}
              </option>
            ))}
          </select>
          <div style={{ fontSize: 12, color: '#666', marginTop: 6 }}>Changing this dropdown will trigger calculation if all fields are filled.</div>
        </label>

        <label>
          Death - Sum Insured (required)
          <input value={deathCover} onChange={(e) => setDeathCover(e.target.value)} style={{ width: '100%' }} type="number" />
        </label>

        <div>
          <button onClick={handleManualCalculate} disabled={loading} style={{ marginRight: 8 }}>
            Calculate
          </button>
          <button onClick={() => { setName(''); setAgeNext(''); setDob(''); setOccupation(''); setDeathCover(''); setResult(null); setError(null); }}>
            Reset
          </button>
        </div>

        {loading && <div>Calculating...</div>}
        {error && <div style={{ color: 'red' }}>Error: {String(error)}</div>}

        {result && (
          <div style={{ padding: 12, border: '1px solid #ddd', marginTop: 10 }}>
            <div><strong>Monthly Premium:</strong> {result.monthlyPremium}</div>
            <div><strong>Annual Premium:</strong> {result.annualPremium}</div>
            <div><strong>Occupation Rating:</strong> {result.occupationRating} (factor: {result.occupationFactor})</div>
            <div><strong>Age used:</strong> {result.ageUsed}</div>
          </div>
        )}
      </div>
    </div>
  )
}
