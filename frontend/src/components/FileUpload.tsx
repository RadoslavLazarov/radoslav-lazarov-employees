import { useRef, useState } from "react";
import { Upload, Loader2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardHeader,
  CardTitle,
  CardDescription,
  CardContent,
} from "@/components/ui/card";
import type { PairResult } from "@/types";
import { API_BASE_URL } from "@/config";

interface FileUploadProps {
  onResult: (result: PairResult | null) => void;
  onError: (error: string) => void;
}

export function FileUpload({ onResult, onError }: FileUploadProps) {
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [loading, setLoading] = useState(false);
  const [fileName, setFileName] = useState<string | null>(null);

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    if (file.size > 10 * 1024 * 1024) {
      onError("File size must not exceed 10 MB.");
      return;
    }

    setFileName(file.name);
    setLoading(true);
    onError("");
    onResult(null);

    try {
      const formData = new FormData();
      formData.append("file", file);

      const response = await fetch(`${API_BASE_URL}/employees/upload`, {
        method: "POST",
        body: formData,
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => null);
        onError(errorData?.error ?? `Server error: ${response.status}`);
        return;
      }

      const data = await response.json();

      if (!data.success) {
        onError(data.message ?? "Upload failed.");
        return;
      }

      if (!data.result) {
        onError(data.message ?? "No overlapping employee pairs found.");
        return;
      }

      onResult(data.result as PairResult);
    } catch {
      onError(
        "Failed to connect to the server. Make sure the backend is running.",
      );
    } finally {
      setLoading(false);
      if (fileInputRef.current) fileInputRef.current.value = "";
    }
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle className="text-lg">Upload CSV File</CardTitle>
        <CardDescription>
          Select a CSV file with employee project data (EmpID, ProjectID,
          DateFrom, DateTo)
        </CardDescription>
      </CardHeader>
      <CardContent>
        <input
          ref={fileInputRef}
          type="file"
          accept=".csv"
          className="hidden"
          onChange={handleFileChange}
        />
        <div className="flex items-center gap-4">
          <Button
            onClick={() => fileInputRef.current?.click()}
            disabled={loading}
            variant="outline"
          >
            {loading ? <Loader2 className="animate-spin" /> : <Upload />}
            {loading ? "Processing..." : "Choose CSV File"}
          </Button>
          {fileName && !loading && (
            <span className="text-sm text-muted-foreground">{fileName}</span>
          )}
        </div>
      </CardContent>
    </Card>
  );
}
