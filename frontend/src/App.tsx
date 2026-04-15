import { useState } from "react";
import { FileUpload } from "@/components/FileUpload";
import { ResultsGrid } from "@/components/ResultsGrid";
import type { PairResult } from "@/types";

function App() {
  const [result, setResult] = useState<PairResult | null>(null);
  const [error, setError] = useState("");

  return (
    <div className="min-h-screen bg-background">
      <div className="mx-auto max-w-4xl space-y-6 p-6">
        <div className="space-y-2">
          <h1 className="text-3xl font-bold tracking-tight">
            Employee Pair Finder
          </h1>
          <p className="text-muted-foreground">
            Identify the pair of employees who have worked together on common
            projects for the longest period of time.
          </p>
        </div>

        <FileUpload onResult={setResult} onError={setError} />

        {error && (
          <div className="rounded-md border border-destructive/50 bg-destructive/10 p-4 text-sm text-destructive">
            {error}
          </div>
        )}

        {result && <ResultsGrid result={result} />}
      </div>
    </div>
  );
}

export default App;
