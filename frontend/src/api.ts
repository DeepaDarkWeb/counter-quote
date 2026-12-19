export interface Job {
  id: number;
  customerName: string;
  material: string;
  createdDate: string;

  shape: string;

  width: number;
  depth: number;

  lHorizontalLength: number;
  lHorizontalDepth: number;
  lVerticalLength: number;
  lVerticalWidth: number;

  uLeftLength: number;
  uLeftWidth: number;
  uMiddleLength: number;
  uMiddleDepth: number;
  uRightLength: number;
  uRightWidth: number;

  edgeType: string;
  edgeLength: number;
  sinkCutouts: number;
  includeInstallation: boolean;
  cornerType: string;
  numberOfCorners: number;

  areaSquareFeet: number;
  materialCost: number;
  fabricationCost: number;
  edgeCost: number;
  cornerCost: number;
  sinkCutoutCost: number;
  installationCost: number;
  totalCost: number;
}

export type NewJob = Omit<Job, 'id' | 'createdDate'>;

async function request<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  const response = await fetch(path, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  });
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    const reasons = problem?.errors ? Object.values(problem.errors).flat().join(' ') : '';
    throw new Error(reasons || `Request failed (${response.status})`);
  }
  return response.json();
}

export const getJobs = () => request<Job[]>('/api/jobs');
export const getJob = (id: number) => request<Job>(`/api/jobs/${id}`);
export const createJob = (job: NewJob) => request<Job>('/api/jobs', 'POST', job);
export const updateJob = (job: Job) => request<Job>(`/api/jobs/${job.id}`, 'PUT', job);


export interface CalculateQuoteRequest {
  material: string;
  areaSquareFeet: number;
  edgeType: string;
  chargeableEdgeLength: number;
  numberOfSinkCutouts: number;
  includeInstallation: boolean;
  cornerType: string;
  numberOfCorners: number;
}

export interface QuoteBreakdown {
  areaSquareFeet: number;
  materialCost: number;
  fabricationCost: number;
  edgeCost: number;
  cornerCost: number;
  numberOfCorners: number;
  sinkCutoutCost: number;
  installationCost: number;
  totalCost: number;
}

export const calculateQuote = (quoteRequest: CalculateQuoteRequest) =>
  request<QuoteBreakdown>(
    '/api/quotes/calculate',
    'POST',
    quoteRequest
  );
