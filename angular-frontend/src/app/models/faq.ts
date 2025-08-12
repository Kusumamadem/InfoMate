export interface FAQ {
    id?: number;
    question: string;
    answer: string;
    category: string;
    tags?: string[];
    lastUpdated?: Date;
    helpful?: number;
}