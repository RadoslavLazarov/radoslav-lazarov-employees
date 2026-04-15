import {
  Card,
  CardHeader,
  CardTitle,
  CardDescription,
  CardContent,
} from "@/components/ui/card";
import {
  Table,
  TableHeader,
  TableBody,
  TableRow,
  TableHead,
  TableCell,
} from "@/components/ui/table";
import type { PairResult } from "@/types";

interface ResultsGridProps {
  result: PairResult;
}

export function ResultsGrid({ result }: ResultsGridProps) {
  return (
    <Card>
      <CardHeader>
        <CardTitle className="text-lg">Longest Working Pair</CardTitle>
        <CardDescription>
          Employee <strong>#{result.employee1Id}</strong> and Employee{" "}
          <strong>#{result.employee2Id}</strong> worked together for a total of{" "}
          <strong>{result.totalDays} days</strong> across{" "}
          {result.commonProjects.length} project
          {result.commonProjects.length !== 1 && "s"}.
        </CardDescription>
      </CardHeader>
      <CardContent>
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>Employee ID #1</TableHead>
              <TableHead>Employee ID #2</TableHead>
              <TableHead>Project ID</TableHead>
              <TableHead className="text-right">Days Worked</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {result.commonProjects.map((project) => (
              <TableRow key={project.projectId}>
                <TableCell>{project.employee1Id}</TableCell>
                <TableCell>{project.employee2Id}</TableCell>
                <TableCell>{project.projectId}</TableCell>
                <TableCell className="text-right">
                  {project.daysWorked}
                </TableCell>
              </TableRow>
            ))}
            <TableRow className="font-semibold bg-muted/50">
              <TableCell colSpan={3}>Total</TableCell>
              <TableCell className="text-right">{result.totalDays}</TableCell>
            </TableRow>
          </TableBody>
        </Table>
      </CardContent>
    </Card>
  );
}
