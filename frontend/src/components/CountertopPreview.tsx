
interface CountertopPreviewProps {
    shape: 'Rectangle' | 'L-Shape' | 'U-Shape';
    width: number;
    depth: number;
  
    // L-shape dimensions
    lHorizontalLength: number;
    lHorizontalDepth: number;
    lVerticalLength: number;
    lVerticalWidth: number;
  
    // U-shape dimensions
    uLeftLength: number;
    uLeftWidth: number;
    uMiddleLength: number;
    uMiddleDepth: number;
    uRightLength: number;
    uRightWidth: number;
  }
  
  export function CountertopPreview({
    shape,
    width,
    depth,
    lHorizontalLength,
    lHorizontalDepth,
    lVerticalLength,
    lVerticalWidth,
    uLeftLength,
    uLeftWidth,
    uMiddleLength,
    uMiddleDepth,
    uRightLength,
    uRightWidth,
  }: CountertopPreviewProps) {
    const svgWidth = 220;
    const svgHeight = 130;
  
    // Rectangle dimensions
    const scale = Math.min(
      svgWidth / Math.max(width, 1),
      svgHeight / Math.max(depth, 1)
    );
  
    const drawingWidth = width * scale;
    const drawingHeight = depth * scale;
  
    const x = (320 - drawingWidth) / 2;
    const y = (170 - drawingHeight) / 2;
  
    // L-shape dimensions
    const lTotalHeight = lHorizontalDepth + lVerticalLength;
  
    const lScale = Math.min(
      svgWidth / Math.max(lHorizontalLength, 1),
      svgHeight / Math.max(lTotalHeight, 1)
    );
  
    const lX = (320 - lHorizontalLength * lScale) / 2;
    const lY = (170 - lTotalHeight * lScale) / 2;
  
    const horizontalDepth = lHorizontalDepth * lScale;
    const verticalWidth = lVerticalWidth * lScale;
    const verticalLength = lVerticalLength * lScale;
    const horizontalLength = lHorizontalLength * lScale;


// U-shape dimensions
const uTotalWidth = uLeftWidth + uMiddleLength + uRightWidth;
const uTotalHeight = uMiddleDepth + Math.max(uLeftLength, uRightLength);

const uScale = Math.min(
  svgWidth / Math.max(uTotalWidth, 1),
  svgHeight / Math.max(uTotalHeight, 1)
);

const uX = (320 - uTotalWidth * uScale) / 2;
const uY = (170 - uTotalHeight * uScale) / 2;

const uLeftW = uLeftWidth * uScale;
const uLeftH = uLeftLength * uScale;
const uMiddleW = uMiddleLength * uScale;
const uMiddleH = uMiddleDepth * uScale;
const uRightH = uRightLength * uScale;

  
    return (
      <section className="card">
        <h2>Countertop drawing</h2>
  
        <svg
          viewBox="0 0 320 220"
          width="100%"
          role="img"
          aria-label={`${shape} countertop preview`}
        >
          {shape === 'Rectangle' && (
            <rect
              x={x}
              y={y}
              width={drawingWidth}
              height={drawingHeight}
              fill="#dbeafe"
              stroke="#2563eb"
              strokeWidth="3"
            />
          )}
  
          {shape === 'L-Shape' && (
            <path
              d={`
                M ${lX} ${lY}
                H ${lX + horizontalLength}
                V ${lY + horizontalDepth}
                H ${lX + verticalWidth}
                V ${lY + horizontalDepth + verticalLength}
                H ${lX}
                Z
              `}
              fill="#dbeafe"
              stroke="#2563eb"
              strokeWidth="3"
              strokeLinejoin="round"
            />
          )}
  
          {shape === 'U-Shape' && (
            <path
            d={`
                M ${uX} ${uY}
                H ${uX + uTotalWidth * uScale}
                V ${uY + uMiddleH + uRightH}
                H ${uX + uLeftW + uMiddleW}
                V ${uY + uMiddleH}
                H ${uX + uLeftW}
                V ${uY + uMiddleH + uLeftH}
                H ${uX}
                Z
              `}
              fill="#dbeafe"
              stroke="#2563eb"
              strokeWidth="3"
              strokeLinejoin="round"
            />
          )}
  
          {shape === 'Rectangle' && (
            <text x="160" y="205" textAnchor="middle" fontSize="12">
              {width} × {depth} inches
            </text>
          )}
  
          {shape === 'L-Shape' && (
            <text x="160" y="205" textAnchor="middle" fontSize="12">
              L-shape: {lHorizontalLength} × {lHorizontalDepth} + {lVerticalLength} × {lVerticalWidth}
            </text>
          )}
        </svg>
      </section>
    );
  }
  