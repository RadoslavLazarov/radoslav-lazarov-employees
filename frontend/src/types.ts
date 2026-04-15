export interface ProjectOverlap {
  employee1Id: number;
  employee2Id: number;
  projectId: number;
  daysWorked: number;
}

export interface PairResult {
  employee1Id: number;
  employee2Id: number;
  totalDays: number;
  commonProjects: ProjectOverlap[];
}
