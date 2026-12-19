
import { useQuery } from '@tanstack/react-query';
import { useParams } from 'react-router-dom';
import { getJob } from '../api';
import { CountertopPreview } from '../components/CountertopPreview';

export function JobPage() {
  const id = Number(useParams().id);

  const { data: job, error, isLoading } = useQuery({
    queryKey: ['jobs', id],
    queryFn: () => getJob(id),
  });

  if (error) return <p className="errors">{error.message}</p>;
  if (isLoading) return <p>Loading...</p>;
  if (!job) return <p>Job not found.</p>;

  const hasDesign = ['Rectangle', 'L-Shape', 'U-Shape'].includes(job.shape);
  const hasQuote = job.areaSquareFeet > 0;

  return (
    <>
      <h1>{job.customerName}</h1>
      <p className="muted">{job.material}</p>

      {hasDesign ? (
        <section className="card">
          <h2>Countertop Drawing</h2>

          <CountertopPreview
            shape={job.shape as 'Rectangle' | 'L-Shape' | 'U-Shape'}
            width={job.width}
            depth={job.depth}
            lHorizontalLength={job.lHorizontalLength}
            lHorizontalDepth={job.lHorizontalDepth}
            lVerticalLength={job.lVerticalLength}
            lVerticalWidth={job.lVerticalWidth}
            uLeftLength={job.uLeftLength}
            uLeftWidth={job.uLeftWidth}
            uMiddleLength={job.uMiddleLength}
            uMiddleDepth={job.uMiddleDepth}
            uRightLength={job.uRightLength}
            uRightWidth={job.uRightWidth}
          />
        </section>
      ) : (
        <section className="card">
          <p className="muted">
            No countertop drawing was saved for this older job.
          </p>
        </section>
      )}

      {hasDesign && (
        <section className="card">
          <h2>Countertop Details</h2>
          <p>Shape: {job.shape}</p>

          {job.shape === 'Rectangle' && (
            <>
              <p>Width: {job.width} inches</p>
              <p>Depth: {job.depth} inches</p>
            </>
          )}

          {job.shape === 'L-Shape' && (
            <>
              <p>Horizontal: {job.lHorizontalLength} × {job.lHorizontalDepth} inches</p>
              <p>Vertical: {job.lVerticalLength} × {job.lVerticalWidth} inches</p>
            </>
          )}

          {job.shape === 'U-Shape' && (
            <>
              <p>Left: {job.uLeftLength} × {job.uLeftWidth} inches</p>
              <p>Middle: {job.uMiddleLength} × {job.uMiddleDepth} inches</p>
              <p>Right: {job.uRightLength} × {job.uRightWidth} inches</p>
            </>
          )}
        </section>
      )}

      {hasQuote && (
        <>
          <section className="card">
            <h2>Pricing Options</h2>
            <p>Material: {job.material}</p>
            <p>Edge type: {job.edgeType}</p>
            <p>Edge length: {job.edgeLength} feet</p>
            <p>Sink cutouts: {job.sinkCutouts}</p>
            <p>Installation: {job.includeInstallation ? 'Included' : 'Not included'}</p>
            <p>Corner type: {job.cornerType}</p>
            <p>Number of corners: {job.numberOfCorners}</p>
          </section>

          <section className="card">
            <h2>Quotation Breakdown</h2>

            <p>Area: {job.areaSquareFeet.toFixed(2)} sq. ft.</p>
            <p>Material Cost: ${job.materialCost.toFixed(2)}</p>
            <p>Fabrication Cost: ${job.fabricationCost.toFixed(2)}</p>
            <p>Edge Cost: ${job.edgeCost.toFixed(2)}</p>
            <p>Corner Cost: ${job.cornerCost.toFixed(2)}</p>
            <p>Sink Cutout Cost: ${job.sinkCutoutCost.toFixed(2)}</p>
            <p>Installation Cost: ${job.installationCost.toFixed(2)}</p>

            <h2>Total: ${job.totalCost.toFixed(2)}</h2>
          </section>
        </>
      )}
    </>
  );
}
