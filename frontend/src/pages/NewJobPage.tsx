
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { type FormEvent, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { calculateQuote, createJob } from '../api';
import { CountertopPreview } from '../components/CountertopPreview';

const MATERIALS = ['Granite', 'Quartz', 'Marble'];
const EDGE_TYPES = ['Eased', 'Bullnose', 'Ogee'];

export function NewJobPage() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const [customerName, setCustomerName] = useState('');
  const [material, setMaterial] = useState('Quartz');
  const [edgeType, setEdgeType] = useState('Eased');
  const [edgeLength, setEdgeLength] = useState(10);
  const [sinkCutouts, setSinkCutouts] = useState(1);
  const [includeInstallation, setIncludeInstallation] = useState(true);
  const [cornerType, setCornerType] = useState('Standard');
const [numberOfCorners, setNumberOfCorners] = useState(4);
  const [shape, setShape] = useState<
  'Rectangle' | 'L-Shape' | 'U-Shape'
>('Rectangle');
const [width, setWidth] = useState(120);
const [depth, setDepth] = useState(25);
const [lHorizontalLength, setLHorizontalLength] = useState(120);
const [lHorizontalDepth, setLHorizontalDepth] = useState(25);
const [lVerticalLength, setLVerticalLength] = useState(60);
const [lVerticalWidth, setLVerticalWidth] = useState(25);
const [uLeftLength, setULeftLength] = useState(60);
const [uLeftWidth, setULeftWidth] = useState(25);

const [uMiddleLength, setUMiddleLength] = useState(120);
const [uMiddleDepth, setUMiddleDepth] = useState(25);

const [uRightLength, setURightLength] = useState(60);
const [uRightWidth, setURightWidth] = useState(25);

  const quote = useMutation({
    mutationFn: calculateQuote,
  });

  const save = useMutation({
    mutationFn: createJob,
    onSuccess: (job) => {
      queryClient.invalidateQueries({ queryKey: ['jobs'] });
      navigate(`/jobs/${job.id}`);
    },
  });

  const handleCalculate = () => {
    const calculatedArea =
    shape === 'Rectangle'
      ? (width * depth) / 144
      : shape === 'L-Shape'
        ? (
            lHorizontalLength * lHorizontalDepth +
            lVerticalLength * lVerticalWidth
          ) / 144
        : (
            uLeftLength * uLeftWidth +
            uMiddleLength * uMiddleDepth +
            uRightLength * uRightWidth
          ) / 144;

  quote.mutate({
    material,
    areaSquareFeet: calculatedArea,
    edgeType,
    chargeableEdgeLength: edgeLength,
    numberOfSinkCutouts: sinkCutouts,
    includeInstallation,
    cornerType,
    numberOfCorners,
  });
  };

  const handleSave = (event: FormEvent) => {
    event.preventDefault();
  
    if (!breakdown) {
      alert('Please calculate the quotation before saving.');
      return;
    }
  
    save.mutate({
      customerName,
      material,
  
      // Countertop details
      shape,
  
      // Rectangle dimensions
      width,
      depth,
  
      // L-shape dimensions
      lHorizontalLength,
      lHorizontalDepth,
      lVerticalLength,
      lVerticalWidth,
  
      // U-shape dimensions
      uLeftLength,
      uLeftWidth,
      uMiddleLength,
      uMiddleDepth,
      uRightLength,
      uRightWidth,
  
      // Pricing options
      edgeType,
      edgeLength,
      sinkCutouts,
      includeInstallation,
      cornerType,
      numberOfCorners,
  
      // Quotation breakdown
      areaSquareFeet: breakdown.areaSquareFeet,
      materialCost: breakdown.materialCost,
      fabricationCost: breakdown.fabricationCost,
      edgeCost: breakdown.edgeCost,
      cornerCost: breakdown.cornerCost,
      sinkCutoutCost: breakdown.sinkCutoutCost,
      installationCost: breakdown.installationCost,
      totalCost: breakdown.totalCost,
    });
  };

  const breakdown = quote.data;

  return (
    <>
      <h1>New countertop quotation</h1>

      <form onSubmit={handleSave}>
      <section className="card form">
  <h2>Customer details</h2>

  <label>
    Customer name
    <input
      type="text"
      value={customerName}
      onChange={(e) => setCustomerName(e.target.value)}
      placeholder="Enter customer name"
      required
    />
  </label>
</section>

      <CountertopPreview
  shape={shape}
  width={width}
  depth={depth}
  lHorizontalLength={lHorizontalLength}
  lHorizontalDepth={lHorizontalDepth}
  lVerticalLength={lVerticalLength}
  lVerticalWidth={lVerticalWidth}
  uLeftLength={uLeftLength}
  uLeftWidth={uLeftWidth}
  uMiddleLength={uMiddleLength}
  uMiddleDepth={uMiddleDepth}
  uRightLength={uRightLength}
  uRightWidth={uRightWidth}
/>

      <section className="card form">
        <h2>Countertop details</h2>

        <label>
    Countertop shape
    <select
      value={shape}
      onChange={(e) =>
        setShape(
          e.target.value as 'Rectangle' | 'L-Shape' | 'U-Shape'
        )
      }
    >
      <option value="Rectangle">Rectangle</option>
      <option value="L-Shape">L-shape</option>
      <option value="U-Shape">U-shape</option>
    </select>
  </label>
</section>

{/* Dimension inputs */}
<section className="card form">
  <h2>Countertop dimensions</h2>
  {shape === 'Rectangle' && (
    <>
      <label>
        Width (inches)
        <input
          type="number"
          min="1"
          value={width}
          onChange={e => setWidth(Number(e.target.value))}
        />
      </label>

      <label>
        Depth (inches)
        <input
          type="number"
          min="1"
          value={depth}
          onChange={e => setDepth(Number(e.target.value))}
        />
      </label>

      <p>Area: {((width * depth) / 144).toFixed(2)} sq. ft.</p>
    </>
  )}

  {shape === 'L-Shape' && (
    <>
      <h3>Horizontal section</h3>

      <label>
        Length (inches)
        <input
          type="number"
          min="1"
          value={lHorizontalLength}
          onChange={e => setLHorizontalLength(Number(e.target.value))}
        />
      </label>

      <label>
        Depth (inches)
        <input
          type="number"
          min="1"
          value={lHorizontalDepth}
          onChange={e => setLHorizontalDepth(Number(e.target.value))}
        />
      </label>

      <h3>Vertical section</h3>

      <label>
        Length (inches)
        <input
          type="number"
          min="1"
          value={lVerticalLength}
          onChange={e => setLVerticalLength(Number(e.target.value))}
        />
      </label>

      <label>
        Width (inches)
        <input
          type="number"
          min="1"
          value={lVerticalWidth}
          onChange={e => setLVerticalWidth(Number(e.target.value))}
        />
      </label>

      <p>
        Calculated area: {(
          (lHorizontalLength * lHorizontalDepth +
           lVerticalLength * lVerticalWidth) / 144
        ).toFixed(2)} sq. ft.
      </p>
    </>
  )}

{shape === 'U-Shape' && (
  <>
    <h3>Left section</h3>

    <label>
      Length (inches)
      <input
        type="number"
        min="1"
        value={uLeftLength}
        onChange={e => setULeftLength(Number(e.target.value))}
      />
    </label>

    <label>
      Width (inches)
      <input
        type="number"
        min="1"
        value={uLeftWidth}
        onChange={e => setULeftWidth(Number(e.target.value))}
      />
    </label>

    <h3>Middle section</h3>

    <label>
      Length (inches)
      <input
        type="number"
        min="1"
        value={uMiddleLength}
        onChange={e => setUMiddleLength(Number(e.target.value))}
      />
    </label>

    <label>
      Depth (inches)
      <input
        type="number"
        min="1"
        value={uMiddleDepth}
        onChange={e => setUMiddleDepth(Number(e.target.value))}
      />
    </label>

    <h3>Right section</h3>

    <label>
      Length (inches)
      <input
        type="number"
        min="1"
        value={uRightLength}
        onChange={e => setURightLength(Number(e.target.value))}
      />
    </label>

    <label>
      Width (inches)
      <input
        type="number"
        min="1"
        value={uRightWidth}
        onChange={e => setURightWidth(Number(e.target.value))}
      />
    </label>

    <p>
      Calculated area: {(
        (
          uLeftLength * uLeftWidth +
          uMiddleLength * uMiddleDepth +
          uRightLength * uRightWidth
        ) / 144
      ).toFixed(2)} sq. ft.
    </p>
  </>
)}
</section> 

<section className="card form">
  <h2>Pricing options</h2>

  <label>
    Material
    <select value={material} onChange={(e) => setMaterial(e.target.value)}>
      {MATERIALS.map((item) => (
        <option key={item} value={item}>{item}</option>
      ))}
    </select>
  </label>

  <label>
    Edge type
    <select value={edgeType} onChange={(e) => setEdgeType(e.target.value)}>
      {EDGE_TYPES.map((item) => (
        <option key={item} value={item}>{item}</option>
      ))}
    </select>
  </label>

  <label>
    Edge length (feet)
    <input
      type="number"
      min="0"
      value={edgeLength}
      onChange={(e) => setEdgeLength(Number(e.target.value))}
    />
  </label>

  <label>
    Number of sink cutouts
    <input
      type="number"
      min="0"
      value={sinkCutouts}
      onChange={(e) => setSinkCutouts(Number(e.target.value))}
    />
  </label>

  <label>
    <input
      type="checkbox"
      checked={includeInstallation}
      onChange={(e) => setIncludeInstallation(e.target.checked)}
    />
    Include installation
  </label>
</section>

<h3>Corner options</h3>

<label>
  Corner type
  <select
    value={cornerType}
    onChange={e => setCornerType(e.target.value)}
  >
    <option value="Standard">Standard</option>
    <option value="Rounded">Rounded</option>
    <option value="Beveled">Beveled</option>
  </select>
</label>

<label>
  Number of corners
  <input
    type="number"
    min="0"
    value={numberOfCorners}
    onChange={e => setNumberOfCorners(Number(e.target.value))}
  />
</label>
<button
  type="button"
  className="button"
  onClick={handleCalculate}
  disabled={quote.isPending}
>
  {quote.isPending ? 'Calculating...' : 'Calculate Quote'}
</button>

{quote.isError && (
  <p role="alert" style={{ color: 'red' }}>
    Failed to calculate quote: {quote.error instanceof Error
      ? quote.error.message
      : 'Unknown error'}
  </p>
)}

{breakdown && (
  <section className="card">
    <h2>Quotation Breakdown</h2>

    <p>Area: {breakdown.areaSquareFeet.toFixed(2)} sq. ft.</p>
    <p>Material Cost: ${breakdown.materialCost.toFixed(2)}</p>
    <p>Fabrication Cost: ${breakdown.fabricationCost.toFixed(2)}</p>
    <p>Edge Cost: ${breakdown.edgeCost.toFixed(2)}</p>
    <p>Corner Cost: ${breakdown.cornerCost.toFixed(2)}</p>
    <p>Sink Cutout Cost: ${breakdown.sinkCutoutCost.toFixed(2)}</p>
    <p>Installation Cost: ${breakdown.installationCost.toFixed(2)}</p>

    <h2>Total: ${breakdown.totalCost.toFixed(2)}</h2>
  </section>
)}


        <button
          type="submit"
          className="button"
          disabled={save.isPending || !customerName.trim() || !breakdown}
        >
          {save.isPending ? 'Saving...' : 'Save job'}
        </button>
      </form>
    </>
  );
}
